$(document).ready(function () {

    $('#btnSupplierSave').on('click', function () {

        saveSupplier();
    });

});

function saveSupplier() {

    const btn = $('#btnSupplierSave');
    $('#btnSupplierSave').prop('disabled', true);

    if (!$('#CreateSupplierForm').valid()) {

        const validator = $('#CreateSupplierForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnSupplierSave').prop('disabled', false);

        return;
    }

    if (!$('#CreateSupplierForm').valid()) {

        console.log($('#CreateSupplierForm').validate().errorList);
        $('#btnSupplierSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('CreateSupplierForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Supplier/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Supplier';

                }, 1000);
                $('#btnSupplierSave').prop('disabled', false);

            }
            else {
                $('#btnSupplierSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnSupplierSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnSupplierSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
