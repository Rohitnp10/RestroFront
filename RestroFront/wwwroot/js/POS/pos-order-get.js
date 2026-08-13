$(document).on('click', '.pos-order-info', function () {

    let orderId = $(this).data('pos-order-id');
    currentSelectedOrderId = orderId;

    HighlightSelectedOrder(orderId);

    GetOrderDetailsByOrderId(orderId);

});



function GetOrderDetailsByOrderId(orderId) {

    ajaxGet({
        url: getBaseUrl() + 'GetOrderDetailsByOrderId?OrderId=' + orderId,

        success: function (res) {

            if (res.success) {

                const data = res.orderData;

                posUpdateCart = mapOrderDataToCart(
                    data.orderDetails,
                    data.variations,
                    data.addons,
                    data.toppings
                );

                $("#Pos-add-more-order-btn").val(data.order.ordersId);
                $("#Pos-pay-bill-popup-btn").val(data.order.ordersId);


                $("#POSOrderId").val(data.order.ordersId);
                $("#POSOrderNo").val(data.order.orderNo);
                $("#POSTableNo").val(data.order.tableId);
                $("#POSOrderType").val(data.order.orderType);
                $("#POSPaxNo").val(data.order.pax);

                $("#pos-order-split-btn").attr("data-order-split-id", data.order.ordersId);
                $("#pos-order-merge-btn").attr("data-order-merge-table-id", data.order.ordersId);
                $("#pos-order-discount-btn").attr("data-order-discount-id", data.order.ordersId);
                $("#btn-reprint-order").val(data.order.ordersId);
                $("#btn-estimate-bill").val(data.order.ordersId);

                
                $("#pos-display-order-no").text(data.order.orderNo);
                $("#pos-display-table-name").text(data.order.tableId);
                $('#POSOrdersNetAmount').text('Rs ' + (data.order.ordersNetAmount ?? 0));
                $('#POSOrdersDiscountAmount').text('Rs ' + (data.order.ordersDiscountAmount ?? 0));
                $('#POSOrdersTaxAmount').text('Rs ' + (data.order.ordersTaxAmount ?? 0));
                $('#POSOrdersTaxableAmount').text('Rs ' + (parseFloat(data.order.ordersNetAmount) - parseFloat(data.order.ordersDiscountAmount)  ?? 0));
                $('#POSOrdersTotalAmount').text('Rs ' + (data.order.ordersTotalAmount ?? 0));

                let html = '';

                data.orderDetails.forEach(orderDetail => {

                    const variations = data.variations.filter(
                        x => x.ordersDetailId === orderDetail.ordersDetailId
                    );

                    const addons = data.addons.filter(
                        x => x.ordersDetailId === orderDetail.ordersDetailId
                    );

                    const toppings = data.toppings.filter(
                        x => x.ordersDetailId === orderDetail.ordersDetailId
                    );

                    let isProcessing = orderDetail.statusName === "Processing";

                    html += `
                <tr class="pos-order-row-details" data-order-id="${orderDetail.ordersId}" data-order-detail-id="${orderDetail.ordersDetailId}" data-order-status-id="${orderDetail.status}" data-order-status-name="${orderDetail.statusName}">
                    <td>
                       <input type="checkbox"
       class="orders-items"
       id="${orderDetail.ordersDetailId}"
       ${isProcessing ? "" : "disabled"} />
                    </td>

                    <td>
                        <div>
                            <strong>${orderDetail.menuName}</strong>
                            <span class="status confirmed">${orderDetail.statusName}</span>
                        </div>

                        <div style="color:#7f7f7f;">
                            Qty : ${orderDetail.quantity}
                        </div>
            `;

                    // Variations
                    variations.forEach(v => {
                        html += `
                    <div class="text-primary ms-3">
                        <i class="fa-solid fa-circle-dot"></i>
                        Variation : ${v.menuVariationName}
                    </div>
                `;
                    });

                    // Addons
                    addons.forEach(a => {
                        html += `
                    <div class="text-success ms-3">
                        <i class="fa-solid fa-plus"></i>
                        Addon : ${a.menuAddonName}
                    </div>
                `;
                    });

                    // Toppings
                    toppings.forEach(t => {
                        html += `
                    <div class="text-warning ms-3">
                        <i class="fa-solid fa-pizza-slice"></i>
                        Topping : ${t.toppingName}
                    </div>
                `;
                    });

                    html += `
                    </td>

                    <td>
                        ${orderDetail.quantity}
                    </td>

                    <td>
                        ${(isMenuVatInclusive
                            ? orderDetail.ordersTotalAmount / 1
                            : orderDetail.ordersTotalAmount
                        ).toFixed(2)}
                    </td>
                </tr>
            `;
                });

                $('.current-order-detail').html(html);

                //Enable Search Menu Button
                $("#filterPosMenu").prop("disabled", false);

                //Display footer actions and calculations summary if hidden
                currentTabStatus();


                if ($(".calculations-summary").is(":hidden")) {
                    $(".calculations-summary").show();
                }

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}



$(document).on('click', '.pos-order-row-details', function (e) {

    if ($(e.target).is('input[type="checkbox"]')) {
        return;
    }

    let orderDetailId = $(this).data('order-detail-id');
    let orderId = $(this).data('order-id');
    let orderStatus = $(this).data('order-status-name');

    $('#MapPopupOrderDetailId').val(orderDetailId);
    $('#OrderCancelDetailItemId').val(orderDetailId);
    $('#OrderReturnDetailItemId').val(orderDetailId);
    $('#OrderComplimentaryDetailItemId').val(orderDetailId);
    $('#OrderComplimentaryOrderId').val(orderId);
    $('#OrderCancelOrderId').val(orderId);

    if ((orderStatus || '').toLowerCase() === 'processing') {
        loadOrderDetailsByIdforCancelOrder(orderDetailId);

        const modalEl = document.getElementById('orderStatusCancelModal');
        const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
        modal.show();
    }
    else if ((orderStatus || '').toLowerCase() === 'served')
    {
        loadOrderDetailsById(orderDetailId);

        const modalEl = document.getElementById('orderStatusReturnComplimentaryModal');
        const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
        modal.show();
    }
});





function loadOrderDetailsById(OrderDetailId) {

    ajaxGet({
        url: getBaseUrl() + 'GetOrderDetailById?OrderDetailId=' + OrderDetailId,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $(".orderDetailModalMenuName").text(res.menuData.name);
                $(".orderDetailModalStatus").text(data.statusName);
                $(".orderDetailModalCreatedDate").text(data.createdDate);
                $(".orderDetailModalUser").text(data.createdBy);


                $(".amount-quantity-calculate").html(`
                    <div class="d-flex justify-content-center align-items-center gap-3 mt-3">
                        <button type="button" class="btn btn-outline-danger btn-sm qty-minus">
                            <i class="fa fa-minus"></i>
                        </button>

                        <input type="text"
                               id="returnQuantity"
                               class="form-control text-center"
                               value="1"
                               data-max-qty="${data.quantity}"
                               style="width:80px;"
                               readonly />

                        <button type="button" class="btn btn-outline-success btn-sm qty-plus">
                            <i class="fa fa-plus"></i>
                        </button>
                    </div>

                    <div class="text-center mt-2">
                        <small class="text-muted">
                            Ordered Quantity : <strong>${data.quantity}</strong>
                        </small>
                    </div>
                `);


            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}



function loadOrderDetailsByIdforCancelOrder(OrderDetailId) {

    ajaxGet({
        url: getBaseUrl() + 'GetOrderDetailById?OrderDetailId=' + OrderDetailId,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $(".orderDetailOrderCancelModalMenuName").text(res.menuData.name);
                $(".orderDetailOrderCancelModalStatus").text(data.statusName);
                $(".orderDetailOrderCancelModalCreatedDate").text(data.createdDate);
                $(".orderDetailOrderCancelModalUser").text(data.createdBy);


                $(".order-cancel-amount-quantity-calculate").html(`
                    <div class="d-flex justify-content-center align-items-center gap-3 mt-3">
                        <button type="button" class="btn btn-outline-danger btn-sm order-cancel-qty-minus">
                            <i class="fa fa-minus"></i>
                        </button>

                        <input type="text"
                               id="orderCancelQuantity"
                               class="form-control text-center"
                               value="1"
                               data-max-qty="${data.quantity}"
                               style="width:80px;"
                               readonly />

                        <button type="button" class="btn btn-outline-success btn-sm order-cancel-qty-plus">
                            <i class="fa fa-plus"></i>
                        </button>
                    </div>

                    <div class="text-center mt-2">
                        <small class="text-muted">
                            Ordered Quantity : <strong>${data.quantity}</strong>
                        </small>
                    </div>
                `);


            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}



$(document).on('click', '.qty-plus', function () {

    let qtyInput = $('#returnQuantity');

    let currentQty = parseInt(qtyInput.val()) || 1;
    let maxQty = parseInt(qtyInput.data('max-qty')) || 1;

    if (currentQty < maxQty) {
        qtyInput.val(currentQty + 1);
    } else {
        toastr.warning('Cannot exceed ordered quantity.');
    }
});


$(document).on('click', '.qty-minus', function () {

    let qtyInput = $('#returnQuantity');

    let currentQty = parseInt(qtyInput.val()) || 1;

    if (currentQty > 1) {
        qtyInput.val(currentQty - 1);
    }
});




$(document).on('click', '.order-cancel-qty-plus', function () {

    let qtyInput = $('#orderCancelQuantity');

    let currentQty = parseInt(qtyInput.val()) || 1;
    let maxQty = parseInt(qtyInput.data('max-qty')) || 1;

    if (currentQty < maxQty) {
        qtyInput.val(currentQty + 1);
    } else {
        toastr.warning('Cannot exceed ordered quantity.');
    }
});


$(document).on('click', '.order-cancel-qty-minus', function () {

    let qtyInput = $('#orderCancelQuantity');

    let currentQty = parseInt(qtyInput.val()) || 1;

    if (currentQty > 1) {
        qtyInput.val(currentQty - 1);
    }
});




//Add More Pos Button
$("#Pos-add-more-order-btn").on('click', function () {
    var ordersId = $("#Pos-add-more-order-btn").val();
    window.location.href = getBaseUrl() + "Order/ModifyOrder?OrderId=" + ordersId;
})