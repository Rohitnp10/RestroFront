$(document).ready(function () {


    $('#btnMergeOrderSave').on('click', function () {

        saveMergeTable();
    });

});

function saveMergeTable() {
    $('#btnMergeOrderSave').prop('disabled', true);

    const btn = $('#btnMergeOrderSave');
    const currentOrderId = $("#MapMergePopupOrderId").val();

    if (currentOrderId <= 0) {
        toastr.error("Error Order Selection");
    }
    console.log(currentOrderId);
    const selectedOrderId = $("#MapMergeSelectedOrderId").val();

    if (selectedOrderId <= 0) {
        toastr.error("Error Order Selection");
    }
    console.log(selectedOrderId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'CreateMergeOrder?CurrentOrderId=' + currentOrderId + "&SelectedOrderId=" + selectedOrderId,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Order/Pos';

                }, 1000);
            }
            else {

                Toast.error(response.message);
                $('#btnMergeOrderSave').prop('disabled', false);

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