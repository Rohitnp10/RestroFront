/* =========================================================================
   loader.js
   Modern Global Loading Overlay System (jQuery + Bootstrap 5)
   Exposes a single global object: Loader
   Designed to pair with toast.js / Toast.

   Usage:
     Loader.show();                          // default full-screen overlay
     Loader.show("Saving employee...");       // overlay with message
     Loader.hide();

     Loader.showTopbar();                    // page-navigation style bar
     Loader.hideTopbar();

     Loader.button($("#btnSave"), true);     // attach inline spinner to a button
     Loader.button($("#btnSave"), false);    // restore button

     // Auto-wire on every jQuery $.ajax call (optional, opt-in):
     Loader.bindAjaxEvents();
   ========================================================================= */

(function (window, $) {
    "use strict";

    /* ---------------------------------------------------------------------
       Configuration (customize here)
       --------------------------------------------------------------------- */
    var config = {
        overlaySelector: "#loaderOverlayCustom",
        topbarSelector: "#loaderTopbarCustom",
        darkMode: false,
        spinnerStyle: "ring",     // "ring" | "dots"
        minVisibleTime: 250,      // ms - avoids flicker on very fast requests
        ajaxAutoBind: false       // set true via configure() to auto show/hide on all $.ajax calls
    };

    /* ---------------------------------------------------------------------
       Internal state
       --------------------------------------------------------------------- */
    var state = {
        requestCount: 0,     // supports nested/overlapping Loader.show() calls
        shownAt: null,
        hideTimeoutId: null,
        topbarRequestCount: 0
    };

    /* ---------------------------------------------------------------------
       Ensure overlay + topbar markup exist. Auto-create if the partial
       wasn't included, same defensive pattern as toast.js.
       --------------------------------------------------------------------- */
    function ensureOverlay() {
        var $overlay = $(config.overlaySelector);

        if ($overlay.length === 0) {
            $overlay = $("<div>", {
                id: "loaderOverlayCustom",
                class: "loader-overlay-custom"
            }).appendTo("body");

            var $card = $("<div>", { class: "loader-card-custom" });
            $card.append(buildSpinnerMarkup());
            $card.append($("<p>", { class: "loader-text-custom d-none" }));
            $overlay.append($card);
        }

        $overlay.toggleClass("loader-dark", !!config.darkMode);
        return $overlay;
    }

    function ensureTopbar() {
        var $topbar = $(config.topbarSelector);

        if ($topbar.length === 0) {
            $topbar = $("<div>", {
                id: "loaderTopbarCustom",
                class: "loader-topbar-custom"
            }).appendTo("body");

            $topbar.append($("<div>", { class: "loader-topbar-fill" }));
        }

        return $topbar;
    }

    function buildSpinnerMarkup() {
        if (config.spinnerStyle === "dots") {
            return $("<div>", { class: "loader-dots-custom" })
                .append("<span></span><span></span><span></span>");
        }
        return $("<div>", { class: "loader-spinner-custom" });
    }

    /* ---------------------------------------------------------------------
       Public API
       --------------------------------------------------------------------- */
    var Loader = {

        /** Override default configuration. Call once at app startup. */
        configure: function (options) {
            $.extend(config, options || {});
            ensureOverlay();
            ensureTopbar();

            if (config.ajaxAutoBind) {
                Loader.bindAjaxEvents();
            }
        },

        /**
         * Show the full-screen overlay. Supports nested calls -
         * the overlay only hides once every show() has a matching hide().
         * @param {string} [message] optional status text under the spinner
         */
        show: function (message) {
            var $overlay = ensureOverlay();

            state.requestCount++;
            if (state.hideTimeoutId) {
                window.clearTimeout(state.hideTimeoutId);
                state.hideTimeoutId = null;
            }

            var $text = $overlay.find(".loader-text-custom");
            if (message) {
                $text.text(message).removeClass("d-none");
            } else {
                $text.addClass("d-none");
            }

            if (!$overlay.hasClass("loader-visible")) {
                state.shownAt = Date.now();
                $overlay.addClass("loader-visible");
            }
        },

        /**
         * Hide the overlay. Respects nested show() calls and enforces
         * a minimum visible time to avoid a jarring flash on fast requests.
         */
        hide: function () {
            if (state.requestCount > 0) {
                state.requestCount--;
            }
            if (state.requestCount > 0) {
                return; // other callers still expect the overlay open
            }

            var $overlay = ensureOverlay();
            var elapsed = state.shownAt ? Date.now() - state.shownAt : config.minVisibleTime;
            var remaining = Math.max(config.minVisibleTime - elapsed, 0);

            state.hideTimeoutId = window.setTimeout(function () {
                $overlay.removeClass("loader-visible");
                state.hideTimeoutId = null;
            }, remaining);
        },

        /** Force-hide regardless of nested show() count (e.g. on error boundary) */
        forceHide: function () {
            state.requestCount = 0;
            ensureOverlay().removeClass("loader-visible");
        },

        /** Top progress bar - good for page navigation / multi-step wizards */
        showTopbar: function () {
            var $topbar = ensureTopbar();
            state.topbarRequestCount++;
            $topbar.addClass("loader-topbar-loading");
        },

        hideTopbar: function () {
            if (state.topbarRequestCount > 0) {
                state.topbarRequestCount--;
            }
            if (state.topbarRequestCount > 0) {
                return;
            }

            var $topbar = ensureTopbar();
            var $fill = $topbar.find(".loader-topbar-fill");

            // Complete the bar to 100% then fade/reset
            $fill.css("width", "100%");
            window.setTimeout(function () {
                $topbar.removeClass("loader-topbar-loading");
                $fill.css("width", "0%");
            }, 250);
        },

        /**
         * Toggle an inline spinner inside a button and disable it while busy.
         * Preserves the original button text/html so it can be restored.
         * @param {jQuery} $btn  the button element
         * @param {boolean} isLoading
         * @param {string} [loadingText] optional text shown while loading
         */
        button: function ($btn, isLoading, loadingText) {
            if (!$btn || $btn.length === 0) {
                return;
            }

            if (isLoading) {
                if (!$btn.data("loader-original-html")) {
                    $btn.data("loader-original-html", $btn.html());
                }

                var isDarkButton = $btn.hasClass("btn-outline-secondary") ||
                    $btn.hasClass("btn-light") ||
                    $btn.hasClass("btn-outline-primary");

                var spinnerClass = "loader-inline-custom" + (isDarkButton ? " loader-inline-dark" : "");
                var label = loadingText || "Please wait...";

                $btn.prop("disabled", true)
                    .attr("aria-busy", "true")
                    .html('<span class="' + spinnerClass + '"></span>' + label);
            } else {
                var original = $btn.data("loader-original-html");
                $btn.prop("disabled", false).removeAttr("aria-busy");
                if (original) {
                    $btn.html(original);
                }
            }
        },

        /** Toggle dark mode at runtime */
        setDarkMode: function (isDark) {
            config.darkMode = !!isDark;
            ensureOverlay();
        },

        /**
         * Optional: automatically show/hide the overlay for every jQuery
         * $.ajax request app-wide. Opt-in only - call once at startup if
         * you want this global behavior instead of manual show()/hide().
         */
        bindAjaxEvents: function () {
            $(document)
                .off("ajaxStart.loaderCustom")
                .off("ajaxStop.loaderCustom")
                .on("ajaxStart.loaderCustom", function () {
                    Loader.show();
                })
                .on("ajaxStop.loaderCustom", function () {
                    Loader.hide();
                });
        },

        /** Remove the global ajaxStart/ajaxStop auto-binding */
        unbindAjaxEvents: function () {
            $(document).off("ajaxStart.loaderCustom").off("ajaxStop.loaderCustom");
        }
    };

    // Expose only "Loader" globally
    window.Loader = Loader;

    $(function () {
        ensureOverlay();
        ensureTopbar();

        if (config.ajaxAutoBind) {
            Loader.bindAjaxEvents();
        }
    });

}(window, jQuery));
