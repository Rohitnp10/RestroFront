

function loadSupplierById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetSupplierById?SupplierId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            // =========================
            // Hidden ID
            // =========================
            $('#SupplierId').val(data.supplierId);

            // =========================
            // TEXT FIELDS
            // =========================
            $('input[name="SupplierName"]').val(data.supplierName ?? '');
            $('input[name="ContactPerson"]').val(data.contactPerson ?? '');
            $('input[name="PhoneNumber"]').val(data.phoneNumber ?? '');
            $('input[name="MobileNumber"]').val(data.mobileNumber ?? '');
            $('input[name="Email"]').val(data.email ?? '');
            $('input[name="PanNumber"]').val(data.panNumber ?? '');
            $('input[name="Address"]').val(data.address ?? '');
            $('input[name="City"]').val(data.city ?? '');
            $('input[name="State"]').val(data.state ?? '');
            $('input[name="Country"]').val(data.country ?? '');
            $('input[name="PostalCode"]').val(data.postalCode ?? '');
            $('input[name="OpeningBalance"]').val(data.openingBalance ?? 0);
            $('textarea[name="Notes"]').val(data.notes ?? '');

            // =========================
            // ATTACHMENT (existing file link)
            // =========================
            if (data.attachments) {
                $('#existingAttachmentLink').html(
                    `<a href="${data.attachments}" target="_blank">View current attachment</a>`
                );
            } else {
                $('#existingAttachmentLink').html('');
            }

            // =========================
            // CHECKBOX
            // =========================
            $('input[name="IsActive"]').prop('checked', data.isActive);

            // =========================
            // OPEN MODAL
            // =========================
            $('#updateSupplierModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}