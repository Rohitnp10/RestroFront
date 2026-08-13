$(document).ready(function () {

    $('#btnSave').on('click', function () {

        saveTable();
    });

});

function saveTable() {

    const btn = $('#btnSave');
    $('#btnSave').prop('disabled', true);


    if (!$('#TableForm').valid()) {

        const validator = $('#TableForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnSave').prop('disabled', false);

        return;
    }

    if (!$('#TableForm').valid()) {
        $('#btnSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('TableForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Table/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Table';

                }, 1000);
                $('#btnSave').prop('disabled', false);

            }
            else {
                $('#btnSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}