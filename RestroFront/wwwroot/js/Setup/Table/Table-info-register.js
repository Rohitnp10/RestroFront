(function () {

    GenericInfoModal.register('Table', {

        url: id => `${getBaseUrl()}GetTableById?TableId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'Table Name', key: 'name' },

            { label: 'Capacity', key: 'capacity' },

            {
                label: 'Occupied',
                key: 'isOccupied',
                format: v => v
                    ? '<span class="status-danger">Occupied</span>'
                    : '<span class="status-success">Available</span>'
            },

            { label: 'Remarks', key: 'remarks' },

            { label: 'Outlet', key: 'outletName' }
        ]

    });

})();