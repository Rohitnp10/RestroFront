(function () {
    GenericInfoModal.register('Staff', {
        url: id => `${getBaseUrl()}GetStaffById?StaffId=${id}`,

        title: d => `${d.firstName} ${d.middleName ? d.middleName + ' ' : ''}${d.lastName}`,

        fields: [
            { label: 'Staff Code', key: 'staffCode' },

            {
                label: 'Staff Name',
                key: 'firstName',
                format: (v, d) =>
                    `${d.firstName} ${d.middleName ? d.middleName + ' ' : ''}${d.lastName}`
            },

            { label: 'Contact Number', key: 'contactNumber' },

            {
                label: 'Alternate Contact',
                key: 'alternateContactNumber'
            },

            { label: 'Email', key: 'emailAddress' },

            { label: 'Address', key: 'address' },

            { label: 'Designation', key: 'designation' },

            {
                label: 'Salary',
                key: 'salary',
                format: v => Number(v).toFixed(2)
            },

            {
                label: 'Date of Birth',
                key: 'dateOfBirth'
            },

            {
                label: 'Joining Date',
                key: 'joiningDate'
            },

            {
                label: 'Status',
                key: 'isActive',
                format: v => v
                    ? '<span class="status-success">Active</span>'
                    : '<span class="status-danger">Inactive</span>'
            }
        ]
    });
})();