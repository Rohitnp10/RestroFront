$(document).ready(function () {

    $('#btnOutletSave').on('click', function () {

        saveOutlet();
    });

});

function saveOutlet() {

    const btn = $('#btnOutletSave');

    $('#btnOutletSave').prop('disabled', true);

    if (!$('#OutletForm').valid()) {

        const validator = $('#OutletForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnOutletSave').prop('disabled', false);

        return;
    }

    if (!$('#OutletForm').valid()) {
        $('#btnOutletSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('OutletForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Outlet/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Table';

                }, 1000);
                $('#btnOutletSave').prop('disabled', false);

            }
            else {
                $('#btnOutletSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnOutletSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnOutletSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}