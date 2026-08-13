$(document).ready(function () {


    $('#btnMenuHeaderSave').on('click', function () {

        saveMenuHeader();
    });

});

function saveMenuHeader() {

    $('#btnMenuHeaderSave').prop('disabled', true);

    const btn = $('#btnMenuHeaderSave');

    if (!$('#MenuHeaderForm').valid()) {

        const validator = $('#MenuHeaderForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnMenuHeaderSave').prop('disabled', false);

        return;
    }

    if (!$('#MenuHeaderForm').valid()) {
        return;
    }

    const form = document.getElementById('MenuHeaderForm');

    const formData = new FormData(form);


    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'MenuHeader/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Menu';

                }, 1000);
            }
            else {
                $('#btnMenuHeaderSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnMenuHeaderSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnMenuHeaderSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}