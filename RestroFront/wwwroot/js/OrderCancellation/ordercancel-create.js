$('#cancelOrderDetailItem').click(function () {
    $('#cancelOrderDetailItem').prop('disabled', true);

    let quantity = parseInt($('#orderCancelQuantity').val()) || 1;

    let orderDetailId = $('#OrderCancelDetailItemId').val();

    let orderId = $('#OrderCancelOrderId').val(); 

    let cancellationReason = $('#OrderDetailItemCancelReason').val();

    if (!cancellationReason || cancellationReason === "Select Cancellation Reason") {
        toastr.warning("Please select a cancellation reason.");
        return;
    }

    const btn = $(this);

    setButtonLoading(btn, true);

    $.ajax({

        url: getBaseUrl() + 'Order/CancelOrderDetailItem',

        type: 'POST',

        contentType: 'application/json',

        data: JSON.stringify({

            OrdersId: orderId,
            OrdersDetailId: orderDetailId,
            Quantity: quantity,
            CancellationRemarks: cancellationReason,
            userId: userData.userId,
            branchId: userData.branchId,
            mode: userData.mode

        }),

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                window.location.reload();
                $('#cancelOrderDetailItem').prop('disabled', false);

            }
            else {

                Toast.error(response.message);
                $('#cancelOrderDetailItem').prop('disabled', false);
            }

        },

        error: function (xhr) {

            handleAjaxError(xhr);

        },

        complete: function () {

            setButtonLoading(btn, false);

        }

    });

});