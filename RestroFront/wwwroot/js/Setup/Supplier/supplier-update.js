


// Bind Supplier Details
$(document).on('click', '.editSupplier', function () {
    var supplierId = $(this).data('supplier-id');
    loadSupplierById(supplierId);
});


$(document).ready(function () {

    $('#btnSupplierUpdate').click(function () {

        updateSupplier();
    });

});

function updateSupplier() {

    const btn = $('#btnSupplierUpdate');
    $('#btnSupplierUpdate').prop('disabled', true);

    if (!$('#UpdateSupplierForm').valid()) {

        const validator = $('#UpdateSupplierForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnSupplierUpdate').prop('disabled', false);

        return;
    }

    const form = document.getElementById('UpdateSupplierForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Supplier/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Supplier';
                }, 1000);
                $('#btnSupplierUpdate').prop('disabled', false);


            } else {
                $('#btnSupplierUpdate').prop('disabled', false);

                Toast.error(res.message);
            }
        },

        error: function (xhr) {
            $('#btnSupplierUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnSupplierUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
