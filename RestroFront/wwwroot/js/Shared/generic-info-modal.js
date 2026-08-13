const GenericInfoModal = (function () {
    const registry = {};

    function register(entityType, options) {
        // options: { url: id => string, title: data => string, fields: [{label, key, format?}] }
        registry[entityType] = options;
    }

    function renderRows(data, fields) {
        const $body = $('#genericInfoModalBody');
        $body.empty();

        fields.forEach(f => {
            let value = data[f.key];
            if (typeof f.format === 'function') value = f.format(value, data);
            if (value === null || value === undefined || value === '') {
                value = '<span class="text-muted">-</span>';
            }
            $body.append(`<dt class="col-sm-5">${f.label}</dt><dd class="col-sm-7">${value}</dd>`);
        });
    }

    function open(entityType, id) {
        const cfg = registry[entityType];
        if (!cfg) { console.error(`No info-modal config for "${entityType}"`); return; }

        const $body = $('#genericInfoModalBody');
        const $loader = $('#genericInfoModalLoader');
        const $error = $('#genericInfoModalError');

        $('#genericInfoModalTitleText').text('Loading...');
        $body.addClass('d-none').empty();
        $error.addClass('d-none').text('');
        $loader.removeClass('d-none');

        bootstrap.Modal.getOrCreateInstance('#genericInfoModal').show();

        ajaxGet({
            url: cfg.url(id),
            success: function (response) {
                $loader.addClass('d-none');

                if (!response || response.success === false) {
                    $error.removeClass('d-none').text(response?.error || response?.message || 'Failed to load details.');
                    return;
                }

                const data = response.data ?? response;
                $('#genericInfoModalTitleText').text(cfg.title ? cfg.title(data) : 'Details');
                renderRows(data, cfg.fields);
                $body.removeClass('d-none');
            },
            error: function () {
                $loader.addClass('d-none');
                $error.removeClass('d-none').text('Something went wrong while fetching details.');
            }
        });
    }

    return { register, open };
})();

// Single delegated handler for every entity
$(document).on('click', '[data-view-info]', function () {
    GenericInfoModal.open($(this).data('view-info'), $(this).data('entity-id'));
});