$(document).ready(function () {


    $('#btnEpaySave').on('click', function () {

        saveEpay();
    });

});

function saveEpay() {
    $('#btnEpaySave').prop('disabled', true);

    const btn = $('#btnEpaySave');

    if (!$('#EpayForm').valid()) {
        return;
    }

    const form = document.getElementById('EpayForm');

    const formData = new FormData(form);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Epay/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Menu';

                }, 1000);
            }
            else {

                toastr.error(response.message);
                $('#btnEpaySave').prop('disabled', false);

            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $('#btnEpaySave').prop('disabled', false);

        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}