(function () {

    GenericInfoModal.register('CashInOut', {

        url: id => `${getBaseUrl()}GetCashInOutById?CashInOutId=${id}`,

        title: d => d.description || 'Cash In/Out',

        fields: [
            {
                label: 'Cash In/Out Type',
                key: 'cashInOutType'
            },

            {
                label: 'Payment Transaction Type',
                key: 'paymentTransactionType'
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