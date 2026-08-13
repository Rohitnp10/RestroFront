
$('#orderDetailItemReturn').click(function () {

    $('#orderDetailItemReturn').prop('disabled', true);


    let quantity = parseInt($('#returnQuantity').val());
    let orderDetailId = $('#OrderReturnDetailItemId').val();
    let Reason = $('#orderDetailReturnReason').val();
    console.log("Return Quantity:", quantity);

    // send quantity to API

    const btn = $(this);
    setButtonLoading(btn, true);

    $.ajax({
        url: getBaseUrl() + 'OrderReturn',
        type: 'POST',
        data: {
            OrderDetailId: orderDetailId,
            ReturnQuantity: quantity,
            Reason: Reason,
            userId: userData.userId,
            branchId: userData.branchId,
            mode: userData.mode
        },
        success: function (response) {


            if (response.success) {
                Toast.success(response.message);
                setTimeout(() => {
                    window.location.href = getBaseUrl() + "Order/POS";
                },1000)

                $('#orderDetailItemReturn').prop('disabled', false);

            }
            else {
                Toast.error(response.message);
                $('#orderDetailItemReturn').prop('disabled', false);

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




