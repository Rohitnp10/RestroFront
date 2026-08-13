$(document).ready(function () {

    $('#btnPaymentOptionsSave').on('click', function () {

        savePaymentOptions();
    });

});

function savePaymentOptions() {

    const btn = $('#btnPaymentOptionsSave');


    if (!$('#CreatePaymentOptionsForm').valid()) {

        const validator = $('#CreatePaymentOptionsForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);

        return;
    }

    if (!$('#CreatePaymentOptionsForm').valid()) {

        console.log($('#CreatePaymentOptionsForm').validate().errorList);

        return;
    }

    const form = document.getElementById('CreatePaymentOptionsForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'PaymentOptions/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'PaymentOptions/Index';

                }, 1000);
            }
            else {

                toastr.error(response.message);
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
