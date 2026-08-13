$(document).ready(function () {

    $('#btnEpayUpdate').click(function () {

        updateEpay();
    });

});

function updateEpay() {

    $('#btnEpayUpdate').prop('disabled', true);
    const btn = $('#btnEpayUpdate');

    if (!$('#UpdateEpayForm').valid()) {

        const validator = $('#UpdateEpayForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnEpayUpdate').prop('disabled', false);

        return;
    }

    const form = document.getElementById('UpdateEpayForm');

    const formData = new FormData(form);


    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Epay/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Epay';
                }, 1000);

            } else {
                $('#btnEpayUpdate').prop('disabled', false);

                Toast.error(res.message);
            }
        },

        error: function (xhr) {
            $('#btnEpayUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnEpayUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
