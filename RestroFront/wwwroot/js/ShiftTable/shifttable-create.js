$(document).ready(function () {


    $('#btnShiftTableSave').on('click', function () {

        saveShiftTable();
    });

});

function saveShiftTable() {

    const btn = $('#btnShiftTableSave');
    const OrderId = $("#MapPopupOrderId").val();
    if (OrderId <= 0) {
        toastr.error("Error Order Selection");
    }
    const TableId = $("#tableSelect").val();

    if (TableId <= 0) {
        toastr.error("Error Order Selection");
    }

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'UpdateOrderTable?OrderId=' + OrderId+ "&TableId=" + TableId,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Order/Pos';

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