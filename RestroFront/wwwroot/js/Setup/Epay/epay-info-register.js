(function () {

    GenericInfoModal.register('Epay', {

        url: id => `${getBaseUrl()}GetEpayById?EpayId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'E-Pay Name', key: 'name' },
            { label: 'Description', key: 'description' }
        ]

    });

})();