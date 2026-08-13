

//OnGoing , Completed and SearchFilter
$(document).on("click", ".Pos-Order-Status", function () {

    $(".Pos-Order-Status").removeClass("active");
    $(this).addClass("active");

    filterOrders();
});


$("#PosSearchOrderFilter").on("input", function () {
    filterOrders();
});

function filterOrders(status, orderType, isall) {

    CheckIfOrderExists();
    currentTabStatus();

    const searchString = $("#PosSearchOrderFilter").val();
    // let status = 0;
    if (status == 0 || status == null || status == undefined) {

        const currentStatus = $('.Pos-Order-Status.active')
            .data('current-selected-pos-status');

        if (currentStatus?.toLowerCase() === "processing") {
            status = 1;
        }
        else if (currentStatus?.toLowerCase() === "completed") {
            status = 2;
        }
    }
    if (isall) {
        status = null;
        orderType = null;
    }

    ajaxGet({
        url: getBaseUrl() + 'getOrderFilters',
        data: {
            searchString: searchString,
            Status: status,
            OrderType: orderType
        },

        success: function (res) {

            if (res.success) {
                renderOrderCards(res.data);
                displayOrdersCount(res.data.length)
            }
            else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}




function renderOrderCards(orders) {

    const container = $(".row.mt-4.g-4");
    container.empty();

    const itemsContainer = $(".current-order-detail");
    itemsContainer.empty();

    if (!orders || orders.length === 0) {

        container.html(`
            <div class="col-12 text-center py-4">
                No orders found.
            </div>
        `);

        return;
    }

    $.each(orders, function (index, order) {

        const activeClass = index === 0 ? "active-order" : "";

        const totalItems =
            (order.processingQty || 0) +
            (order.servedQty || 0) +
            (order.complimentaryQty || 0);

        const orderDate = getRelativeTime(order.ordersDate); // Yesterday, 2 days ago, etc.

        const html = `
            <div class="col-md-4 pos-order-info" data-pos-order-id="${order.ordersId}">
                <div class="order-card ${activeClass}">
                    <div class="card-head">
                        <span>${order.tableName}</span>
                        <i class="fa-solid fa-ellipsis-vertical pos-options-display"
                           data-pos-display-itemid="${order.ordersId}"></i>
                    </div>

                    <div class="order-body">

                        <div>
                            <strong style="color:#268bd3;">
                                Serial No: #${order.orderNo}
                            </strong>

                            <span class="value-orange">
                                Rs ${Number(order.ordersTotalAmount).toFixed(2)}
                            </span>
                        </div>

                        <div class="mt-2">
                            Order Name:
                        </div>

                        <div>
                            Created By:
                            <span style="color:#444;">${order.createdBy}</span>
                        </div>

                        <div>
                            Total Items:
                            <span class="mini-badge">${order.processingQty}</span>

                            <span class="mini-badge"
                                  style="border-color:#9ccc65;color:#7cb342;">
                                  ${order.servedQty}
                            </span>

                           

                            <span class="mini-badge"
                                  style="border-color:#8e44ad;color:#8e44ad;">
                                  ${order.complimentaryQty}
                            </span>

                            = <span class="mini-badge"
                                    style="border-color:#f0c36d;color:#d79b22;">
                                    ${totalItems}
                              </span>
                        </div>

                        <div class="mt-2" style="color:#d79b22;">
                            ${orderDate}
                        </div>

                    </div>
                </div>
            </div>
        `;

        container.append(html);
    });
}




function getRelativeTime(dateString) {

    const date = new Date(dateString);
    const now = new Date();

    const diffMs = now - date;
    const diffMinutes = Math.floor(diffMs / (1000 * 60));
    const diffHours = Math.floor(diffMinutes / 60);
    const diffDays = Math.floor(diffHours / 24);

    if (diffMinutes < 1)
        return "Just now";

    if (diffMinutes < 60)
        return `${diffMinutes} minute${diffMinutes > 1 ? "s" : ""} ago`;

    if (diffHours < 24)
        return `${diffHours} hour${diffHours > 1 ? "s" : ""} ago`;

    if (diffDays === 1)
        return "Yesterday";

    if (diffDays < 30)
        return `${diffDays} days ago`;

    return date.toLocaleDateString();
}

function clearContainer() {
    const container = $(".row.mt-4.g-4");
    container.empty();
}


//All Orders Filter


$("#display-all-pos-orders").on("click", function () {
    filterOrders(null,null,false);
});

//All Inhouse Filter

$("#display-in-house-orders").on("click", function () {
    filterOrders(null, 1,false);
});

//All Takeaway Filter

$("#display-takeaway-house-orders").on("click", function () {
    filterOrders(null, 2,false);
});


//Check If PosOrderId is > 0
function CheckIfOrderExists() {
    $("#filterPosMenu").prop("disabled", true);
    $("#POSOrderId").val(0);

    var ordersId = $("#POSOrderId").val();
    console.log(ordersId);

    if (ordersId == 0 || ordersId == null || ordersId == undefined) {
        $(".footer-actions").hide();
        $(".calculations-summary").hide();
       
    } else {
        $(".footer-actions").show();
        $(".calculations-summary").show();
    }
}

function currentTabStatus() {

    const currentStatus = $('.Pos-Order-Status.active')
        .data('current-selected-pos-status');

    let posOrderId = Number($("#POSOrderId").val());
    if (currentStatus.toLowerCase() == "completed") {
        $(".pay-area").hide();
        $(".footer-actions").hide();
    }
    else if (currentStatus.toLowerCase() == "processing" && posOrderId > 0) {
        $(".footer-actions").show();
        $(".pay-area").show();

    }
}

$(document).on("click", ".top-bar .tab-btn", function () {

    $(".top-bar .tab-btn").removeClass("active");

    $(this).addClass("active");
});

function displayOrdersCount(count) {
    const currentStatus = $('.Pos-Order-Status.active')
        .data('current-selected-pos-status');
    if (currentStatus.toLowerCase() == "completed") {
        $(".processing-badge").hide();
        $(".completed-badge").text(count);
        $(".completed-badge").show();

    }
    else if (currentStatus.toLowerCase() == "processing") {
        $(".processing-badge").text(count);
        $(".processing-badge").show();

        $(".completed-badge").hide();

    }
}




$(document).on("click", "#btn-reprint-order", function () {
    var $btn = $(this);

    // Try value first
    var orderId = parseInt($btn.val(), 10) || 0;

    // Fallback to data-token-order-id
    if (orderId === 0) {
        orderId = parseInt($btn.data("token-order-id"), 10) || 0;
    }

    // Still invalid
    if (orderId === 0) {
        Toast.error("Order Id cannot be 0.");
        return;
    }

    setButtonLoading($btn, true);

    $.ajax({
        url: getBaseUrl() + "ReprintOrderAsync",
        type: "POST",
        data: { orderId: orderId },
        success: function (response) {
            if (response.success) {
                Toast.success("Bill print job queued");
            } else {
                Toast.error(response.message || "Failed to queue print job. Printer may not be mapped");
            }
        },
        error: function (xhr) {
            handleAjaxError(xhr);
        },
        complete: function () {
            setButtonLoading($btn, false);
        }
    });
});