(function () {

    GenericInfoModal.register('PosCard', {

        url: id => `${getBaseUrl()}GetPosCardById?PosCardId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'POS Card Name', key: 'name' },
            { label: 'Description', key: 'description' }
        ]

    });

})();