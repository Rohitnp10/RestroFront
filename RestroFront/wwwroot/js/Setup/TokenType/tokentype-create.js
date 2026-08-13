$(document).ready(function () {

    $('#btnTokenTypeSave').on('click', function () {

        saveTokenType();
    });

});

function saveTokenType() {
    $('#btnTokenTypeSave').prop('disabled', true);

    const btn = $('#btnTokenTypeSave');

    if (!$('#TokenTypeForm').valid()) {

        const validator = $('#TokenTypeForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnTokenTypeSave').prop('disabled', false);

        return;
    }


    if (!$('#TokenTypeForm').valid()) {
        $('#btnTokenTypeSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('TokenTypeForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'TokenType/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    location.reload();

                }, 1000);
                $('#btnTokenTypeSave').prop('disabled', false);

            }
            else {
                $('#btnTokenTypeSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnTokenTypeSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnTokenTypeSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}