$(document).ready(function () {

    $('#UpdatebtnMenuHeaderSave').on('click', function () {

        updateMenuHeader();

    });

});

function updateMenuHeader() {

    const btn = $('#UpdatebtnMenuHeaderSave');

    $('#UpdatebtnMenuHeaderSave').prop('disabled', true);

    if (!$('#UpdateMenuHeaderForm').valid()) {

        const validator = $('#UpdateMenuHeaderForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#UpdatebtnMenuHeaderSave').prop('disabled', false);

        return;
    }

    if (!$('#UpdateMenuHeaderForm').valid()) {
        return;
    }

    const model = {

        menuHeaderId:
            parseInt($('#UpdateMenuHeaderId').val()) || 0,

        title:
            $('#UpdateMenuHeaderTitle').val(),

        description:
            $('#UpdateMenuHeaderDescription').val()
    };

    const formData = new FormData();


    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    formData.append(
        "model",
        JSON.stringify(model)
    );

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'MenuHeader/Edit',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.reload();

                }, 1000);
                $('#UpdatebtnMenuHeaderSave').prop('disabled', false);

            }
            else {

                Toast.error(response.message);
                $('#UpdatebtnMenuHeaderSave').prop('disabled', false);

            }
        },

        error: function (xhr) {
            $('#UpdatebtnMenuHeaderSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}