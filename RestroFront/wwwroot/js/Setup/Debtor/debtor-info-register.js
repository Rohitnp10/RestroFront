(function () {
    GenericInfoModal.register('Debtor', {
        url: id => `${getBaseUrl()}GetDebtorById?DebtorId=${id}`,

        title: d => d.name,

        fields: [
            { label: 'Debtor Name', key: 'name' },
            { label: 'Contact Number', key: 'contactNumber' },
            { label: 'Backup Contact Number', key: 'backupContactNumber' },
            { label: 'Email', key: 'email' },
            { label: 'Address', key: 'address' },
            { label: 'Date of Birth', key: 'dateofBirth' },
            { label: 'Anniversary Date', key: 'anniversaryDate' },
            {
                label: 'Previous Credit Amount',
                key: 'perviousCreditAmount',
                format: v => Number(v).toFixed(2)
            },
           
            { label: 'PAN Number', key: 'panNumber' }
            
        ]
    });
})();