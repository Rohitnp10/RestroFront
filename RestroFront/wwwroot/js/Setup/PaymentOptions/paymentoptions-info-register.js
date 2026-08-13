(function () {

    GenericInfoModal.register('PaymentOptions', {

        url: id => `${getBaseUrl()}GetPaymentOptionsById?PaymentOptionsId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'Payment Option Name', key: 'name' },
            { label: 'Alias', key: 'alias' },
            { label: 'Description', key: 'description' }
        ]

    });

})();