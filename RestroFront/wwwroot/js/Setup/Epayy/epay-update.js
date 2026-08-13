$(document).ready(function () {

    $('#UpdatebtnEpaySave').on('click', function () {

        updateEpay();

    });

});

function updateEpay() {
    $('#UpdatebtnEpaySave').prop('disabled', true);

    const btn = $('#UpdatebtnEpaySave');

    if (!$('#UpdateEpayForm').valid()) {
        return;
    }

    const model = {

        EpayId:
            parseInt($('#UpdateEpayId').val()) || 0,

        title:
            $('#UpdateEpayTitle').val(),

        description:
            $('#UpdateEpayDescription').val()
    };

    const formData = new FormData();

    formData.append(
        "model",
        JSON.stringify(model)
    );

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Epay/Edit',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.reload();

                }, 1000);
            }
            else {

                toastr.error(response.message);
                $('#UpdatebtnEpaySave').prop('disabled', false);

            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $('#UpdatebtnEpaySave').prop('disabled', false);

        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}