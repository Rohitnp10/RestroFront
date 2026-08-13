(function () {
    GenericInfoModal.register('Bank', {
        url: id => `${getBaseUrl()}GetBankById?BankId=${id}`,
        title: d => d.bankName,
        fields: [
            { label: 'Bank Name', key: 'bankName' },
            { label: 'Contact Person', key: 'contactPerson' },
            { label: 'Phone Number', key: 'phoneNumber' },
            { label: 'Email', key: 'email' },
            { label: 'Address', key: 'address' },
            { label: 'Opening Balance', key: 'openingBalance', format: v => Number(v).toFixed(2) }
        ]
    });
})();