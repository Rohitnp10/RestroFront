const orderTypeMap = {
    "InHouse": 1,
    "TakeAway": 2
    // "Delivery": 3
};


function buildUpdateOrderPayload() {
    let details = [];

    posUpdateCart.forEach(item => {
        details.push({
            ordersDetailId: item.ordersDetailId,
            menuId: item.menuId,
            quantity: item.quantity,
            unitPrice: item.unitPrice,

            ordersNetAmount: item.unitPrice * item.quantity,
            ordersTotalAmount: item.unitPrice * item.quantity,

            remarks: item.remarks || "",
            dateDeleted: item.isDeleted ? new Date().toISOString() : null,
            isActive: !item.isDeleted,

            menuVariationId: item.variation ? item.variation.menuVariationId : null,
            variationPrice: item.variation ? item.variation.price : 0,

            addons: item.addons.map(addon => ({
                menuAddonId: addon.menuAddonId,
                addonPrice: addon.price
            })),

            toppings: item.toppings.map(topping => ({
                menuToppingId: topping.menuToppingId,
                toppingPrice: topping.price
            }))
        });
    });

    return {
        ordersId: $("#POSOrderId").val(),
        orderNo: $("#POSOrderNo").val(),
        ordersDate: new Date().toISOString(),
        tableId: $("#POSTableNo").val(),
        status: 1,
        orderType: orderTypeMap[$("#POSOrderType").val()],
        notes: $("#orderRemarks").val(),
        // pax: Number($("#noOfCustomers").val()) || null,
        pax: Number($("#POSPaxNo").val()),
        ordersNetAmount: Number($("#POSOrdersNetAmount").text().replace(/[^0-9.]/g, "")) || 0, //Subtotal
        ordersDiscountAmount: Number($("#POSOrdersDiscountAmount").text().replace(/[^0-9.]/g, "")) || 0,
        ordersTaxAmount: Number($("#POSOrdersTaxAmount").text().replace(/[^0-9.]/g, "")) || 0,
        ordersNetAmountIncTax:
            (Number($("#POSOrdersTaxableAmount").text().replace(/[^0-9.]/g, "")) || 0) +
            (Number($("#POSOrdersTaxAmount").text().replace(/[^0-9.]/g, "")) || 0),
        ordersTotalAmount: Number($("#POSOrdersTotalAmount").text().replace(/[^0-9.]/g, "")) || 0,
        userId: userData.userId,
        mode: userData.mode,
        ordersDetails: details
    };
}



$("#update-pos-order-items").on("click", function () {
    $('#update-pos-order-items').prop('disabled', true);

    const model = buildUpdateOrderPayload();

    $.ajax({
        url: '/Order/Edit',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(model),
        headers: {
            "RequestVerificationToken":
                $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (res) {

            if (res.success) {
                Toast.success("Order Updated Successfully");


                setTimeout(() => {
                    window.location.href = getBaseUrl() + "Order/POS"
                }, 1000)

                $('#update-pos-order-items').prop('disabled', false);

            }
            else {
                Toast.error(res.message);
                $('#update-pos-order-items').prop('disabled', false);

            }
        },

        error: function () {
            Toast.error("Something went wrong");
        }
    });
});