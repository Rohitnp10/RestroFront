/* =========================================================================
   toast.js
   Modern Toast Notification System (jQuery + Bootstrap 5 + Font Awesome)
   Exposes a single global object: Toast

   Usage:
     Toast.success("Saved successfully");
     Toast.error("Validation Failed", "Please enter employee name.");
     Toast.warning("Low Stock");
     Toast.info("Restaurant is closing in 30 minutes.");
     Toast.show({ type:'success', title:'Saved', message:'...', duration:3000 });
   ========================================================================= */

(function (window, $) {
    "use strict";

    /* ---------------------------------------------------------------------
       Configuration (customize here)
       --------------------------------------------------------------------- */
    var config = {
        position: "top-right",   // top-right | top-left | bottom-right | bottom-left | top-center | bottom-center
        maxVisible: 5,            // max toasts visible at once
        defaultDuration: 4000,    // ms, 0 = persistent (must be closed manually)
        preventDuplicates: true,  // ignore identical title+message while one is showing
        darkMode: false,          // true = apply .toast-dark theme
        soundEnabled: false,      // play a sound on show
        soundUrl: null,           // url to a short notification sound (optional)
        containerSelector: "#toastContainerCustom"
    };

    /* ---------------------------------------------------------------------
       Internal state (kept inside closure, not global)
       --------------------------------------------------------------------- */
    var state = {
        queue: [],          // waiting toasts when stack is full
        active: [],         // currently visible toast records {id, $el, timerId, ...}
        idCounter: 0
    };

    /* Icon + label map per type */
    var TYPE_META = {
        success: { icon: "fa-circle-check", label: "Success" },
        error: { icon: "fa-circle-exclamation", label: "Error" },
        warning: { icon: "fa-triangle-exclamation", label: "Warning" },
        info: { icon: "fa-circle-info", label: "Info" }
    };

    /* ---------------------------------------------------------------------
       Ensure the container exists in the DOM. If the partial wasn't
       included, we create one automatically so Toast still works.
       --------------------------------------------------------------------- */
    function ensureContainer() {
        var $container = $(config.containerSelector);

        if ($container.length === 0) {
            $container = $("<div>", {
                id: "toastContainerCustom",
                class: "toast-container-custom"
            }).appendTo("body");
        }

        $container.attr("data-position", config.position);
        $container.toggleClass("toast-dark", !!config.darkMode);

        return $container;
    }

    /* ---------------------------------------------------------------------
       Build the HTML markup for a single toast
       --------------------------------------------------------------------- */
    function buildToastMarkup(record) {
        var meta = TYPE_META[record.type] || TYPE_META.info;

        var $toast = $("<div>", {
            class: "toast-item-custom toast-enter toast-" + record.type,
            "data-toast-id": record.id,
            role: "alert"
        });

        // Icon
        var $icon = $("<div>", { class: "toast-icon-custom" })
            .append($("<i>", { class: "fa-solid " + meta.icon }));

        // Content (title + message + optional action button)
        var $content = $("<div>", { class: "toast-content-custom" });

        if (record.title) {
            $content.append($("<p>", { class: "toast-title-custom", text: record.title }));
        }

        if (record.message) {
            $content.append($("<p>", { class: "toast-message-custom", text: record.message }));
        }

        if (record.actionText && typeof record.onAction === "function") {
            $content.append(
                $("<button>", {
                    type: "button",
                    class: "toast-action-custom",
                    text: record.actionText
                })
            );
        }

        // Close button
        var $close = $("<button>", {
            type: "button",
            class: "toast-close-custom",
            "aria-label": "Close"
        }).append($("<i>", { class: "fa-solid fa-xmark" }));

        // Progress bar (only when duration > 0)
        var $progressTrack = $("<div>", { class: "toast-progress-track-custom" });
        if (record.duration > 0) {
            $progressTrack.append($("<div>", { class: "toast-progress-bar-custom" }));
        }

        $toast.append($icon, $content, $close, $progressTrack);

        return $toast;
    }

    /* ---------------------------------------------------------------------
       Start (or restart) the auto-dismiss timer + progress bar animation
       --------------------------------------------------------------------- */
    function startTimer(record) {
        if (record.duration <= 0) {
            return; // persistent toast, no timer
        }

        var $bar = record.$el.find(".toast-progress-bar-custom");

        // Reset then animate the bar from 100% -> 0%
        $bar.css("transition", "none").css("transform", "scaleX(1)");

        // Force reflow so the transition restarts cleanly
        void $bar[0] && $bar[0].offsetWidth;

        window.requestAnimationFrame(function () {
            $bar.css("transition", "transform " + record.remaining + "ms linear")
                .css("transform", "scaleX(0)");
        });

        record.startedAt = Date.now();

        record.timerId = window.setTimeout(function () {
            removeToast(record.id);
        }, record.remaining);
    }

    /* ---------------------------------------------------------------------
       Pause timer on hover (freezes progress bar at current width)
       --------------------------------------------------------------------- */
    function pauseTimer(record) {
        if (record.duration <= 0 || !record.timerId) {
            return;
        }

        window.clearTimeout(record.timerId);
        record.timerId = null;

        var elapsed = Date.now() - record.startedAt;
        record.remaining = Math.max(record.remaining - elapsed, 0);

        // Freeze the bar exactly where it is
        var $bar = record.$el.find(".toast-progress-bar-custom");
        var currentTransform = window.getComputedStyle($bar[0]).transform;
        record.$el.addClass("toast-paused");
        $bar.css("transform", currentTransform);
    }

    /* ---------------------------------------------------------------------
       Resume timer after mouse leaves
       --------------------------------------------------------------------- */
    function resumeTimer(record) {
        if (record.duration <= 0 || record.remaining <= 0) {
            return;
        }
        record.$el.removeClass("toast-paused");
        startTimer(record);
    }

    /* ---------------------------------------------------------------------
       Reposition remaining toasts is handled automatically by flexbox
       (gap + flex-direction). We just need smooth CSS transitions on
       layout which are already declared in toast.css.
       --------------------------------------------------------------------- */

    /* ---------------------------------------------------------------------
       Remove a toast by id (fade out then detach, then process queue)
       --------------------------------------------------------------------- */
    function removeToast(id) {
        var index = -1;
        for (var i = 0; i < state.active.length; i++) {
            if (state.active[i].id === id) {
                index = i;
                break;
            }
        }
        if (index === -1) {
            return;
        }

        var record = state.active[index];

        if (record.timerId) {
            window.clearTimeout(record.timerId);
        }

        record.$el.removeClass("toast-enter").addClass("toast-exit");

        record.$el.on("animationend.toastExit", function () {
            record.$el.remove();
        });

        state.active.splice(index, 1);

        // Pull next item from queue, if any
        processQueue();
    }

    /* ---------------------------------------------------------------------
       Check the queue and display next toast if we have room
       --------------------------------------------------------------------- */
    function processQueue() {
        if (state.queue.length === 0) {
            return;
        }
        if (state.active.length >= config.maxVisible) {
            return;
        }

        var next = state.queue.shift();
        renderToast(next);
    }

    /* ---------------------------------------------------------------------
       Check if an identical toast (same type+title+message) is already
       active or queued, to prevent duplicate spam.
       --------------------------------------------------------------------- */
    function isDuplicate(options) {
        if (!config.preventDuplicates) {
            return false;
        }

        function matches(record) {
            return record.type === options.type &&
                record.title === options.title &&
                record.message === options.message;
        }

        return state.active.some(matches) || state.queue.some(matches);
    }

    /* ---------------------------------------------------------------------
       Actually create the DOM node, attach events, and start its timer
       --------------------------------------------------------------------- */
    function renderToast(record) {
        var $container = ensureContainer();
        record.$el = buildToastMarkup(record);

        // New notifications appear on top => prepend for top-* positions
        // and append for bottom-* positions (column-reverse flips visually)
        if (config.position.indexOf("bottom") === 0) {
            $container.append(record.$el);
        } else {
            $container.prepend(record.$el);
        }

        state.active.push(record);

        // Click on action button
        record.$el.on("click", ".toast-action-custom", function (e) {
            e.stopPropagation();
            if (typeof record.onAction === "function") {
                record.onAction();
            }
            removeToast(record.id);
        });

        // Click on close button
        record.$el.on("click", ".toast-close-custom", function (e) {
            e.stopPropagation();
            removeToast(record.id);
        });

        // Click anywhere else on the toast dismisses it too
        record.$el.on("click", function () {
            removeToast(record.id);
        });

        // Hover pauses / resumes the timer
        record.$el.on("mouseenter", function () {
            pauseTimer(record);
        });
        record.$el.on("mouseleave", function () {
            resumeTimer(record);
        });

        startTimer(record);
        playSoundIfEnabled(record.type);
    }

    /* ---------------------------------------------------------------------
       Optional sound support
       --------------------------------------------------------------------- */
    function playSoundIfEnabled(type) {
        if (!config.soundEnabled || !config.soundUrl) {
            return;
        }
        try {
            var audio = new Audio(config.soundUrl);
            audio.volume = 0.4;
            audio.play().catch(function () {
                /* autoplay restrictions - fail silently */
            });
        } catch (e) {
            /* ignore */
        }
    }

    /* ---------------------------------------------------------------------
       Core entry point used by all public methods
       --------------------------------------------------------------------- */
    function enqueueToast(options) {
        var type = (options.type || "info").toLowerCase();
        if (!TYPE_META[type]) {
            type = "info";
        }

        var duration = (typeof options.duration === "number")
            ? options.duration
            : config.defaultDuration;

        var record = {
            id: ++state.idCounter,
            type: type,
            title: options.title || "",
            message: options.message || "",
            duration: duration,
            remaining: duration,
            startedAt: null,
            timerId: null,
            actionText: options.actionText || null,
            onAction: options.onAction || null
        };

        if (!record.title && !record.message) {
            return; // nothing to show
        }

        if (isDuplicate(record)) {
            return;
        }

        if (state.active.length >= config.maxVisible) {
            state.queue.push(record);
        } else {
            renderToast(record);
        }
    }

    /* ---------------------------------------------------------------------
       Helper to normalize the (title, message) vs (message) call style
       used by success/error/warning/info shorthand methods.
       --------------------------------------------------------------------- */
    function normalizeArgs(a, b) {
        // Toast.success("message")  => title empty, message = a
        // Toast.success("title", "message") => title = a, message = b
        if (typeof b === "undefined") {
            return { title: "", message: a };
        }
        return { title: a, message: b };
    }

    /* ---------------------------------------------------------------------
       Public API
       --------------------------------------------------------------------- */
    var Toast = {

        /** Override default configuration. Call once at app startup. */
        configure: function (options) {
            $.extend(config, options || {});
            ensureContainer();
        },

        /** Generic method - full control over the toast options */
        show: function (options) {
            enqueueToast(options || {});
        },

        success: function (a, b) {
            var parts = normalizeArgs(a, b);
            enqueueToast({ type: "success", title: parts.title, message: parts.message });
        },

        error: function (a, b) {
            var parts = normalizeArgs(a, b);
            enqueueToast({ type: "error", title: parts.title, message: parts.message });
        },

        warning: function (a, b) {
            var parts = normalizeArgs(a, b);
            enqueueToast({ type: "warning", title: parts.title, message: parts.message });
        },

        info: function (a, b) {
            var parts = normalizeArgs(a, b);
            enqueueToast({ type: "info", title: parts.title, message: parts.message });
        },

        /** Dismiss every visible/queued toast immediately */
        clearAll: function () {
            state.queue = [];
            state.active.slice().forEach(function (record) {
                removeToast(record.id);
            });
        },

        /** Toggle dark mode at runtime */
        setDarkMode: function (isDark) {
            config.darkMode = !!isDark;
            ensureContainer();
        },

        /** Change stack position at runtime */
        setPosition: function (position) {
            config.position = position;
            ensureContainer();
        }
    };

    // Expose only "Toast" globally
    window.Toast = Toast;

    /* ---------------------------------------------------------------------
       Auto read TempData-driven toast on page load.
       Looks for a hidden element rendered by _ToastPartial.cshtml with
       data attributes populated from TempData in the Razor Page.
       --------------------------------------------------------------------- */
    $(function () {
        ensureContainer();

        var $bootData = $("#toastBootData");
        if ($bootData.length === 0) {
            return;
        }

        var type = $bootData.data("type");
        var title = $bootData.data("title");
        var message = $bootData.data("message");

        if (type && message) {
            enqueueToast({
                type: type,
                title: title || "",
                message: message,
                duration: config.defaultDuration
            });
        }
    });

}(window, jQuery));





// Toast.success("Saved successfully");
// Toast.error("Validation Failed", "Please enter employee name.");
// Toast.warning("Low Stock");
// Toast.info("Restaurant is closing in 30 minutes.");

// Toast.show({
//     type: "success",
//     title: "Saved",
//     message: "Employee saved successfully",
//     duration: 3000
// });

// // Persistent toast (user must close manually)
// Toast.show({
//     type: "error",
//     title: "Connection Lost",
//     message: "Retrying in background...",
//     duration: 0
// });

// // With an action button
// Toast.show({
//     type: "info",
//     title: "New Order",
//     message: "Table 4 placed a new order.",
//     actionText: "View",
//     onAction: function () {
//         window.location.href = "/Orders/Details/123";
//     }
// });

