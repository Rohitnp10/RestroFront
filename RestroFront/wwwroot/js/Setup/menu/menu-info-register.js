(function () {

    GenericInfoModal.register('Menu', {

        url: id => `${getBaseUrl()}GetMenuById?MenuId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'Menu Name', key: 'name' },

            { label: 'Description', key: 'description' },

            {
                label: 'Price',
                key: 'price',
                format: v => Number(v).toFixed(2)
            },

            { label: 'Sort Order', key: 'sortOrder' },

            {
                label: 'Popular',
                key: 'isPopular',
                format: v => v
                    ? '<span class="status-success">Yes</span>'
                    : '<span class="status-danger">No</span>'
            },

            {
                label: 'Free',
                key: 'isFree',
                format: v => v
                    ? '<span class="status-success">Yes</span>'
                    : '<span class="status-danger">No</span>'
            }
        ]

    });

})();