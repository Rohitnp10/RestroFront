(function () {

    GenericInfoModal.register('BankInOut', {

        url: id => `${getBaseUrl()}GetBankInOutById?BankInOutId=${id}`,

        title: d => d.description || 'Bank In/Out',

        fields: [
            {
                label: 'Type',
                key: 'bankInOutType'
            },

            {
                label: 'Source',
                key: 'sourceMode'
            },

            {
                label: 'Amount',
                key: 'amount',
                format: v => Number(v).toFixed(2)
            },

            {
                label: 'Date',
                key: 'date'
            },

            {
                label: 'Description',
                key: 'description'
            }
        ]

    });

})();