$(document).ready(function () {

    $('#btnEpaySave').on('click', function () {

        saveEpay();
    });

});

function saveEpay() {

    const btn = $('#btnEpaySave');
    $('#btnEpaySave').prop('disabled', true);


    if (!$('#CreateEpayForm').valid()) {

        const validator = $('#CreateEpayForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnEpaySave').prop('disabled', false);

        return;
    }


    if (!$('#CreateEpayForm').valid()) {

        console.log($('#CreateEpayForm').validate().errorList);
        $('#btnEpaySave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('CreateEpayForm');

    const formData = new FormData(form);


    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Epay/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Epay';

                }, 1000);
                $('#btnEpaySave').prop('disabled', false);

            }
            else {
                $('#btnEpaySave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnEpaySave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnEpaySave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
