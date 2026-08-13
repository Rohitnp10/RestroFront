(function () {
    GenericInfoModal.register('Supplier', {
        url: id => `${getBaseUrl()}GetSupplierById?SupplierId=${id}`,
        title: d => d.supplierName,
        fields: [
            { label: 'Supplier Name', key: 'supplierName' },
            { label: 'Contact Person', key: 'contactPerson' },
            { label: 'Phone Number', key: 'phoneNumber' },
            { label: 'Email', key: 'email' },
            { label: 'Address', key: 'address' },
            { label: 'Opening Balance', key: 'openingBalance', format: v => Number(v).toFixed(2) },
            { label: 'Net Balance', key: 'netBalance', format: v => Number(v).toFixed(2) },
            { label: 'Status', key: 'isActive', format: v => v ? '<span class="status-success">Active</span>' : '<span class="status-danger">Inactive</span>' }
        ]
    });
})();