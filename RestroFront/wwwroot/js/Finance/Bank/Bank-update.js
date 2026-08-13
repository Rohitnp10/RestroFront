$(document).ready(function () {

    $('#btnBankUpdate').click(function () {

        updateBank();
    });

});

function updateBank() {

    const btn = $('#btnBankUpdate');
    $('#btnBankUpdate').prop('disabled', true);


    if (!$('#UpdateBankForm').valid()) {

        const validator = $('#UpdateBankForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnBankUpdate').prop('disabled', false);

        return;
    }

    const form = document.getElementById('UpdateBankForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Bank/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Bank';
                }, 1000);

            } else {
                Toast.error(res.message);
                $('#btnBankUpdate').prop('disabled', false);

            }
        },

        error: function (xhr) {
            $('#btnBankUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnBankUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
