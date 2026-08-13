(function () {
    'use strict';

    function initFlatSearch($input, $table, excludeSelector, delay) {
        const $rows = $table.children('tbody').children('tr').not(excludeSelector);
        let timer;

        $input.on('keyup', function () {
            clearTimeout(timer);
            const val = $(this).val().toLowerCase().trim();
            timer = setTimeout(function () {
                $rows.each(function () {
                    const match = val === '' || $(this).text().toLowerCase().indexOf(val) > -1;
                    $(this).toggle(match);
                });
            }, delay);
        });
    }

    function initGroupSearch($input, $table, excludeSelector, delay) {
        const $allRows = $table.children('tbody').children('tr').not(excludeSelector);
        const rowEls = $allRows.toArray(); // raw DOM elements, so we can read/write inline style directly
        const groups = {};

        rowEls.forEach(function (el) {
            const $row = $(el);
            const groupId = $row.data('search-group');
            if (!groupId) return;
            if (!groups[groupId]) groups[groupId] = [];
            groups[groupId].push(el);
        });

        let timer;
        let preSearchDisplay = null; // el -> inline display value, captured right before first filter pass

        $input.on('keyup', function () {
            clearTimeout(timer);
            const val = $(this).val().toLowerCase().trim();

            timer = setTimeout(function () {
                if (val === '') {
                    // restore exactly what each row's inline display was before searching began
                    if (preSearchDisplay) {
                        rowEls.forEach(function (el) {
                            el.style.display = preSearchDisplay.get(el) || '';
                        });
                        preSearchDisplay = null;
                    }
                    return;
                }

                if (!preSearchDisplay) {
                    preSearchDisplay = new Map();
                    rowEls.forEach(function (el) {
                        preSearchDisplay.set(el, el.style.display);
                    });
                }

                $.each(groups, function (groupId, groupEls) {
                    const $group = $(groupEls);
                    const combinedText = $group.text().toLowerCase();
                    const match = combinedText.indexOf(val) > -1;
                    $group.toggle(match);
                });
            }, delay);
        });
    }

    function init(inputEl) {
        const $input = $(inputEl);
        const targetSelector = $input.data('search-target');
        const excludeSelector = $input.data('search-exclude') || '.grand-total-row';
        const delay = parseInt($input.data('search-delay')) || 150;
        const mode = $input.data('search-mode');

        if (!targetSelector) {
            console.warn('table-search: missing data-search-target on', inputEl);
            return;
        }

        const $table = $(targetSelector);
        const hasGroups = $table.find('[data-search-group]').length > 0;
        const useGroupMode = mode === 'group' || (mode !== 'flat' && hasGroups);

        if (useGroupMode) {
            initGroupSearch($input, $table, excludeSelector, delay);
        } else {
            initFlatSearch($input, $table, excludeSelector, delay);
        }
    }

    $(function () {
        $('[data-role="table-search"]').each(function () { init(this); });
    });

    window.TableSearch = { init: init };
})();