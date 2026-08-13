$(document).ready(function () {

    $('#btnPosCardSave').on('click', function () {

        savePosCard();
    });

});

function savePosCard() {

    const btn = $('#btnPosCardSave');
    $('#btnPosCardSave').prop('disabled', true);

    if (!$('#CreatePosCardForm').valid()) {

        const validator = $('#CreatePosCardForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnPosCardSave').prop('disabled', false);

        return;
    }

    if (!$('#CreatePosCardForm').valid()) {

        console.log($('#CreatePosCardForm').validate().errorList);
        $('#btnPosCardSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('CreatePosCardForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'PosCard/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'PosCard';

                }, 1000);
                $('#btnPosCardSave').prop('disabled', false);

            }
            else {
                $('#btnPosCardSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnPosCardSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnPosCardSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
