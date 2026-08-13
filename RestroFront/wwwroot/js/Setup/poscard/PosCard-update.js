$(document).ready(function () {

    $('#btnPosCardUpdate').click(function () {

        updatePosCard();
    });

});

function updatePosCard() {

    const btn = $('#btnPosCardUpdate');


    if (!$('#UpdatePosCardForm').valid()) {
        $('#btnPosCardUpdate').prop('disabled', true);

        const validator = $('#UpdatePosCardForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnPosCardUpdate').prop('disabled', false);

        return;
    }

    const form = document.getElementById('UpdatePosCardForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'PosCard/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'PosCard';
                }, 1000);
                $('#btnPosCardUpdate').prop('disabled', false);


            } else {
                Toast.error(res.message);
                $('#btnPosCardUpdate').prop('disabled', false);

            }
        },

        error: function (xhr) {
            $('#btnPosCardUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnPosCardUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
