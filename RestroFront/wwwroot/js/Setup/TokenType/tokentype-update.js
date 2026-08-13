$(document).ready(function () {

    $('#UpdatebtnTokenTypeSave').on('click', function () {

        updateTokenType();
    });

});

function updateTokenType() {

    const btn = $('#UpdatebtnTokenTypeSave');
    $('#UpdatebtnTokenTypeSave').prop('disabled', true);

    const model = {

        tokenTypeId:
            parseInt($('#UpdateTokenTypeId').val()),

        name:
            $('#UpdateTokenTypeName').val(),

        alias:
            $('#UpdateTokenTypeAlias').val(),

        description:
            $('#UpdateTokenTypeDescription').val(),

        userId: userData.userId,

        mode: userData.mode,

        branchId: userData.branchId
    };

    setButtonLoading(btn, true);

    $.ajax({

        url: getBaseUrl() + 'TokenType/Edit',

        type: 'POST',

        contentType: 'application/json',

        data: JSON.stringify(model),

        headers: {
            "RequestVerificationToken":
                $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                $('#UpdateTokenTypeModal').modal('hide');

                setTimeout(() => {

                    location.reload();

                }, 1000);
                $('#UpdatebtnTokenTypeSave').prop('disabled', false);

            }
            else {

                Toast.error(res.message);
                $('#UpdatebtnTokenTypeSave').prop('disabled', false);

            }
        },

        error: function (xhr) {
            $('#UpdatebtnTokenTypeSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#UpdatebtnTokenTypeSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}