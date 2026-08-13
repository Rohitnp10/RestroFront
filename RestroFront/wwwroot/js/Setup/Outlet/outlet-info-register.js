(function () {

    GenericInfoModal.register('Outlet', {

        url: id => `${getBaseUrl()}GetOutletById?OutletId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'Outlet Name', key: 'name' },
            { label: 'Location', key: 'location' },
            { label: 'Phone Number', key: 'phoneNumber' }
        ]

    });

})();