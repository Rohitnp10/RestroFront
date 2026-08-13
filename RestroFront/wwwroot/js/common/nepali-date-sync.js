/**
 * NepaliDateSync
 * Generic, reusable English (AD) <-> Nepali (BS) date picker sync.
 * Follows the same data-attribute-driven pattern as table-search.js.
 *
 * NOTE: The Nepali Date Picker widget sets input.value directly without
 * dispatching a native 'change'/'input' event (confirmed behavior — their
 * own Angular/React integration guides work around this the same way).
 * We intercept the native value setter instead of listening for an event
 * that never fires.
 *
 * AUTO-INIT (recommended, data-attribute driven):
 * <input type="text" id="FromDateEn" name="fromDate" class="form-control"
 *        data-date-sync="FromDate" data-date-role="english" />
 * <input type="text" id="FromDateNp" class="form-control"
 *        data-date-sync="FromDate" data-date-role="nepali" />
 *
 * Then: NepaliDateSync.init();   // wires up every pair found in the page/modal
 *
 * MANUAL INIT (single pair, e.g. inside a dynamically-loaded modal):
 * NepaliDateSync.initPair('#FromDateEn', '#FromDateNp');
 */
(function (window, $) {
    'use strict';

    const DATE_FMT = 'YYYY-MM-DD';
    const instances = {}; // keyed by englishSelector -> { fpInstance, npSelector, enSelector }

    // Native <input>.value property descriptor (same one every browser uses internally).
    const nativeValueDescriptor = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value');

    /**
     * Overrides an input's value setter so ANY assignment to .value
     * (ours, jQuery's, or a third-party widget's) triggers a callback.
     * Safe to call once per element — guarded via a data flag.
     */
    function watchValue(el, onSet) {
        if (!el || el._nepaliDateSyncWatched) return;
        el._nepaliDateSyncWatched = true;

        Object.defineProperty(el, 'value', {
            configurable: true,
            get: function () {
                return nativeValueDescriptor.get.call(this);
            },
            set: function (val) {
                nativeValueDescriptor.set.call(this, val);
                onSet(val);
            }
        });
    }

    function syncNepaliFromEnglish(enSelector, npSelector) {
        const enVal = $(enSelector).val();

        if (!enVal) {
            $(npSelector).val('');
            return;
        }

        try {
            const bsDate = NepaliFunctions.AD2BS(enVal, DATE_FMT, DATE_FMT);
            $(npSelector).val(bsDate);
        } catch (e) {
            console.error('[NepaliDateSync] AD2BS conversion failed for', enVal, e);
        }
    }

    function syncEnglishFromNepali(npSelector, enSelector) {
        const npVal = $(npSelector).val();
        if (!npVal) return;

        try {
            const adDate = NepaliFunctions.BS2AD(npVal, DATE_FMT, DATE_FMT);

            const inst = instances[enSelector];
            if (inst && inst.fpInstance) {
                inst.fpInstance.setDate(adDate, false); // false = don't re-trigger onChange (avoid loop)
            } else {
                $(enSelector).val(adDate);
            }
        } catch (e) {
            console.error('[NepaliDateSync] BS2AD conversion failed for', npVal, e);
        }
    }

    /**
     * Wire up a single English/Nepali input pair.
     */
    function initPair(enSelector, npSelector, options) {
        options = options || {};

        const $en = $(enSelector);
        const $np = $(npSelector);

        if (!$en.length || !$np.length) {
            console.warn('[NepaliDateSync] Missing element(s) for pair', enSelector, npSelector);
            return null;
        }

        if (instances[enSelector]) {
            return instances[enSelector];
        }

        const fpOptions = Object.assign(
            {
                dateFormat: 'Y-m-d',
                allowInput: true,
                onChange: function () {
                    syncNepaliFromEnglish(enSelector, npSelector);
                }
            },
            options.flatpickrOptions || {}
        );

        const fpInstance = flatpickr($en[0], fpOptions);

        const npOptions = Object.assign({ dateFormat: DATE_FMT }, options.nepaliOptions || {});
        $np[0].NepaliDatePicker(npOptions);

        // Primary sync path: intercept the widget's direct .value assignment.
        watchValue($np[0], function () {
            syncEnglishFromNepali(npSelector, enSelector);
        });

        // Fallback path in case a future library version does dispatch a real event —
        // harmless no-op double-sync if both fire, since values will already match.
        $(document).on('change.nepaliDateSync input.nepaliDateSync', npSelector, function () {
            syncEnglishFromNepali(npSelector, enSelector);
        });

        instances[enSelector] = { fpInstance: fpInstance, npSelector: npSelector, enSelector: enSelector };

        if (options.syncOnInit !== false) {
            syncNepaliFromEnglish(enSelector, npSelector);
        }

        return instances[enSelector];
    }

    function init(context) {
        const scope = context ? $(context) : $(document);
        const groups = {};

        scope.find('[data-date-sync]').addBack('[data-date-sync]').each(function () {
            const key = $(this).data('date-sync');
            const role = ($(this).data('date-role') || '').toLowerCase();

            if (!groups[key]) groups[key] = {};
            if (role === 'english') groups[key].en = this;
            if (role === 'nepali') groups[key].np = this;
        });

        Object.keys(groups).forEach(function (key) {
            const group = groups[key];

            if (!group.en || !group.np) {
                console.warn('[NepaliDateSync] Incomplete pair for data-date-sync="' + key + '"');
                return;
            }
            if (!group.en.id || !group.np.id) {
                console.warn('[NepaliDateSync] Both inputs need an id attribute for key "' + key + '"');
                return;
            }

            initPair('#' + group.en.id, '#' + group.np.id);
        });
    }

    function destroyPair(enSelector, npSelector) {
        const inst = instances[enSelector];

        if (inst && inst.fpInstance) {
            inst.fpInstance.destroy();
        }

        $(document).off('change.nepaliDateSync input.nepaliDateSync', npSelector);
        delete instances[enSelector];
    }

    window.NepaliDateSync = {
        init: init,
        initPair: initPair,
        destroyPair: destroyPair,
        syncNepaliFromEnglish: syncNepaliFromEnglish,
        syncEnglishFromNepali: syncEnglishFromNepali
    };

})(window, jQuery);