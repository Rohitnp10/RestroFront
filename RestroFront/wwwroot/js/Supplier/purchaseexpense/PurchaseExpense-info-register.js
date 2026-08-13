(function () {

    GenericInfoModal.register('PurchaseExpense', {

        url: id => `${getBaseUrl()}GetPurchaseExpenseById?PurchaseExpenseId=${id}`,

        title: d => d.expenseNumber || 'Purchase Expense',

        fields: [
            {
                label: 'Expense Number',
                key: 'expenseNumber'
            },

            {
                label: 'Expense Date',
                key: 'expenseDate'
            },

            {
                label: 'Amount',
                key: 'amount',
                format: v => Number(v).toFixed(2)
            },

            {
                label: 'Payment Method',
                key: 'paymentMethod'
            },

            {
                label: 'Reference Number',
                key: 'referenceNumber'
            },

            {
                label: 'Description',
                key: 'description'
            }
        ]

    });

})();