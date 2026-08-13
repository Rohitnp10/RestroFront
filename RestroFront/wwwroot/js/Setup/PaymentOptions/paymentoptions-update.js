$(document).ready(function () {

    $('#btnPaymentOptionsUpdate').click(function () {

        updatePaymentOptions();
    });

});

function updatePaymentOptions() {

    const btn = $('#btnPaymentOptionsUpdate');

    if (!$('#UpdatePaymentOptionsForm').valid()) {

        const validator = $('#UpdatePaymentOptionsForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);

        return;
    }

    const form = document.getElementById('UpdatePaymentOptionsForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'PaymentOptions/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'PaymentOptions/Index';
                }, 1000);

            } else {
                toastr.error(res.message);
            }
        },

        error: function (xhr) {
            handleAjaxError(xhr);
        },

        complete: function () {
            setButtonLoading(btn, false);
        }
    });
}
