(function () {

    GenericInfoModal.register('Printer', {

        url: id => `${getBaseUrl()}GetPrinterById?PrinterId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'Printer Name', key: 'name' },
            { label: 'IP Address', key: 'ipAddress' },
            { label: 'Port', key: 'port' },

            {
                label: 'Active',
                key: 'isActive',
                format: v => v
                    ? '<span class="status-success">Active</span>'
                    : '<span class="status-danger">Inactive</span>'
            },

            {
                label: 'Online',
                key: 'isOnline',
                format: v => v
                    ? '<span class="status-success">Online</span>'
                    : '<span class="status-danger">Offline</span>'
            },

            { label: 'Outlet ID', key: 'outletId' },
            { label: 'Connection Type', key: 'connectionType' },
            { label: 'Last Ping Time', key: 'lastPingTime' }
        ]

    });

})();