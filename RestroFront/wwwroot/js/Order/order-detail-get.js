$(document).ready(function () {
    InitialLoadPaymentMap();
    loadSelectPaymentOptions();
});


// $(document).on("click", ".order-card", function () {
//     const id = $(this).data("id");
//     loadOrderDetailByOrderId(id)
// });




function loadOrderDetailByOrderId(id) {
    $('#global-loader').fadeIn(150);
    ajaxGet({
        url: getBaseUrl() + 'Order/GetOrderDetailsByOrderId?OrderId=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;
                $("#OrderBillId").val(id);
                $('.paymentModalPopup').attr('data-current-orderid', id);
                const orderCalculation = data.orderCalculation;
                const orderDetails = data.ordersDetail;
                //Updating OrderId of PayMore Button in OrderLists
                $("#modify-order").data("id", orderCalculation.ordersId);
                // =========================
                // UPDATE ORDER ITEMS
                // =========================

                let itemHtml = '';

                orderDetails.forEach(item => {

                    itemHtml += `
            
                <div class="d-flex justify-content-between align-items-center border-bottom py-2">

                    <div>
                        <input type="checkbox" />

                        ${item.menuName}

                        <span class="text-warning">+</span>

                        <span class="status-confirmed ms-2">
                            Confirmed
                        </span>
                    </div>

                    <div>${item.quantity}</div>

                    <div>${item.ordersTotalAmount}</div>

                </div>
            `;
                });

                $('#order-items-container').html(itemHtml);


                // =========================
                // UPDATE BILL SUMMARY
                // =========================

                const billHtml = `

            <div class="d-flex justify-content-between">
                <span>Sub Total</span>
                <span id='OrdersNetAmount'>Rs ${orderCalculation.ordersNetAmount}</span>
            </div>

            <div class="d-flex justify-content-between">
                <span>Discount Amount</span>
                <span id='OrdersDiscountAmount'>Rs ${orderCalculation.ordersDiscountAmount}</span>
            </div>

            <div class="d-flex justify-content-between">
                <span>Service Charge (13%)</span>
                <span id='OrdersTaxAmount'>Rs ${orderCalculation.ordersTaxAmount}</span>
            </div>

            <div class="d-flex justify-content-between fw-bold">
                <span>Total After Service</span>
                <span id='OrdersTotalAmount'>Rs ${orderCalculation.ordersTotalAmount}</span>
            </div>
        `;
                $('#bill-summary-container').html(billHtml);

                openPaymentModal(orderCalculation);

                //Payment Options Display in PaymentModal Popup
                loadSelectPaymentOptions();

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        },
        complete: function () {

            $('#global-loader').fadeOut(150);

            // if (options.complete) {
            //     options.complete();
            // }
        }
    });
}



$(document).on("click", ".modify-order-redirect", function () {
    const id = $(this).data("id");
    loadOrderByOrderId(id)

});

function loadOrderByOrderId(id) {
    window.location.href = getBaseUrl() + "Order/ModifyOrder?OrderId=" + id
}

function openPaymentModal(orderCalculation) {
    $('#modal-subtotal').text('Rs ' + orderCalculation.ordersNetAmount);
    $('#modal-orderdiscountamount').text('Rs ' + orderCalculation.ordersDiscountAmount);
    $('#modal-tax').text('Rs ' + orderCalculation.ordersTaxAmount);
    $('#modal-total').text('Rs ' + orderCalculation.ordersTotalAmount);
}

//Mapping Value of Initial OrderId to PaymentModal

function InitialLoadPaymentMap() {
    $('#modal-subtotal').text($("#OrdersNetAmount").text());
    $('#modal-discount').text($("#OrdersDiscountAmount").text());
    $('#modal-tax').text($("#OrdersTaxAmount").text());
    $('#modal-total').text($("#OrdersTotalAmount").text());
}

function loadSelectPaymentOptions() {
    let optionsHtml = "";

    window.paymentOptions.forEach(x => {
        optionsHtml += `<option value="${x.PaymentOptionsId}">${x.Name}</option>`;
    });

    $("#paymentProviderSelect").html(optionsHtml);
}

