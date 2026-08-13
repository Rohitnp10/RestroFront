
// $(document).on('click', '[data-bs-target="#updateCustomerModal"]', function () {

//     let debtorId = $(this).data('debtor-id');
//     $('#MapPopupOrderId').val(orderId);
//     loadUnOccupiedTables(isOccupied);

// });



function loadDebtorById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetDebtorById?DebtorId=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                // 🔥 Hidden ID (if needed)
                $('#DebtorId').val(data.debtorId);

                // 🔥 Basic Info
                $('#viewName').text(data.name ?? '-');
                $('#viewContact').text(data.contactNumber ?? '-');
                $('#viewBackupContact').text(data.backupContactNumber ?? '-');
                $('#viewEmail').text(data.email ?? '-');
                $('#viewAddress').text(data.address ?? '-');

                // 🔥 Dates formatting
                $('#viewDob').text(
                    data.dateofBirth
                        ? new Date(data.dateofBirth).toLocaleDateString()
                        : '-'
                );

                $('#viewAnniversary').text(
                    data.anniversaryDate
                        ? new Date(data.anniversaryDate).toLocaleDateString()
                        : '-'
                );

                // 🔥 PAN / Discount
                $('#viewPan').text(data.panNumber ?? '-');
                $('#viewDiscount').text((data.defaultDiscountPercentage ?? 0) + ' %');

                // 🔥 Allow Credit (nice UI)
                $('#viewAllowCredit').html(
                    data.allowCredit
                        ? `<span class="text-success"><i class="fa fa-check-circle"></i> Yes</span>`
                        : `<span class="text-danger"><i class="fa fa-times-circle"></i> No</span>`
                );

                // 🔥 Customer Type enum
                let typeText = '-';
                if (data.type === 1) typeText = "Individual";
                if (data.type === 2) typeText = "Company";

                $('#viewType').text(typeText);

                // 🔥 OPEN MODAL AFTER BINDING
                $('#viewCustomerModal').modal('show');

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}