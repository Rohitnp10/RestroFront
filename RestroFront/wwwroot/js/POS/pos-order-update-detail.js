$(document).on('click', '#update-items-status', function () {
    $('#update-items-status').prop('disabled', true);

    var selectedOrderDetailIds = [];

    $('.pos-order-row-details').each(function () {

        if ($(this).find('.orders-items').is(':checked')) {
            selectedOrderDetailIds.push($(this).data('order-detail-id'));
        }

    });

    if (selectedOrderDetailIds.length === 0) {
        toastr.warning("Please select at least one item.");
        return;
    }

    const btn = $(this);
    setButtonLoading(btn, true);

    $.ajax({
        url: getBaseUrl() + 'UpdateOrderDetailsDeliveryStatus',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(selectedOrderDetailIds),
        success: function (response) {

            if (response.success) {
                toastr.success(response.message);

                // optional UI refresh
                GetOrderDetailsByOrderId(response.orderid)
                $(".pay-btn").show();
                $(".add-btn").show();
                $(".add-deliver-items-btn").hide();

                $('#update-items-status').prop('disabled', false);

            }
            else {
                toastr.error(response.message);
                $('#update-items-status').prop('disabled', false);

            }
        },
        error: function (xhr) {
            handleAjaxError(xhr);
            $('#update-pos-order-items').prop('disabled', false);

        },
        complete: function () {
            setButtonLoading(btn, false);
        }
    });

});



// $(document).on('click', '#cancelOrderDetailItem', function () {

//     const btn = $('#cancelOrderDetailItem');
//     var OrderDetailId = $('#OrderCancelDetailItemId').val(); 
//     var cancelReason = $('#OrderDetailItemCancelReason').val(); 
    
//     setButtonLoading(btn, true);

//     ajaxPostWithFile({

//         url: getBaseUrl() + 'CancelOrderDetailItem?OrderDetailId=' + OrderDetailId + "&CancelReason=" + cancelReason,

//         success: function (response) {

//             if (response.success) {

//                 toastr.success(response.message);

//                 setTimeout(() => {

//                     window.location.href =
//                         getBaseUrl() + 'Order/POS';

//                 }, 1000);
//             }
//             else {

//                 toastr.error(response.message);
//             }
//         },

//         error: function (xhr) {

//             handleAjaxError(xhr);
//         },

//         complete: function () {

//             setButtonLoading(btn, false);
//         }
//     });

// });

