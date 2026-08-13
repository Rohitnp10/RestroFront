
// $('#orderDetailItemComplimentary').click(function () {

//     let quantity = parseInt($('#returnQuantity').val());
//     let orderDetailId = $('#OrderComplimentaryDetailItemId').val();
//     let Reason = $('#orderDetailReturnReason').val();

//     // send quantity to API

//     const btn = $(this);
//     setButtonLoading(btn, true);

//     $.ajax({
//         url: getBaseUrl() + 'ComplimentaryOrder',
//         type: 'POST',
//         data: {
//             OrderDetailId: orderDetailId,
//             Reason: Reason
//         },
//         success: function (response) {


//             if (response.success) {
//                 toastr.success(response.message);
//                 window.location.reload();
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




$('#orderDetailItemComplimentary').click(function () {

    $('#orderDetailItemComplimentary').prop('disabled', true);

    let quantity =
        parseInt($('#returnQuantity').val());


    let orderDetailId =
        $('#OrderComplimentaryDetailItemId').val();



    let orderId =
        $('#OrderComplimentaryOrderId').val();



    const btn = $(this);


    setButtonLoading(btn, true);



    $.ajax({

        url: getBaseUrl() +
            'Order/CreateComplimentary',


        type: 'POST',


        contentType: 'application/json',


        data: JSON.stringify({

            OrdersId: orderId,

            OrdersDetailId: orderDetailId,

            Quantity: quantity

        }),



        success: function (response) {


            if (response.success) {

                Toast.success(
                    response.message
                );


                window.location.reload();
                $('#orderDetailItemComplimentary').prop('disabled', false);

            }
            else {
                Toast.error(
                    response.message
                );
                $('#orderDetailItemComplimentary').prop('disabled', false);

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
