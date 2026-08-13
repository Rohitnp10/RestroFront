

function buildUpdateOrderPayload() {
    let details = [];

    updateCart.forEach(item => {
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
    // updateCart.forEach(item => {

    //     // Divide only for newly added items
    //     const shouldDivideVat = isMenuVatInclusive && item.ordersDetailId === 0;

    //     const unitPrice = Number(
    //         (shouldDivideVat ? item.unitPrice / 1.13 : item.unitPrice).toFixed(2)
    //     );

    //     const variationPrice = item.variation
    //         ? Number(
    //             (shouldDivideVat ? item.variation.price / 1.13 : item.variation.price).toFixed(2)
    //         )
    //         : 0;

    //     details.push({
    //         ordersDetailId: item.ordersDetailId,
    //         menuId: item.menuId,
    //         quantity: item.quantity,
    //         unitPrice: unitPrice,

    //         ordersNetAmount: Number((unitPrice * item.quantity).toFixed(2)),
    //         ordersTotalAmount: Number((unitPrice * item.quantity).toFixed(2)),

    //         remarks: item.remarks || "",
    //         dateDeleted: item.isDeleted ? new Date().toISOString() : null,
    //         isActive: !item.isDeleted,

    //         menuVariationId: item.variation
    //             ? item.variation.menuVariationId
    //             : null,

    //         variationPrice: variationPrice,

    //         addons: item.addons.map(addon => ({
    //             menuAddonId: addon.menuAddonId,
    //             addonPrice: Number(
    //                 (
    //                     shouldDivideVat
    //                         ? addon.price / 1.13
    //                         : addon.price
    //                 ).toFixed(2)
    //             )
    //         })),

    //         toppings: item.toppings.map(topping => ({
    //             menuToppingId: topping.menuToppingId,
    //             toppingPrice: Number(
    //                 (
    //                     shouldDivideVat
    //                         ? topping.price / 1.13
    //                         : topping.price
    //                 ).toFixed(2)
    //             )
    //         }))
    //     });
    // });

    return {
        ordersId: Number($("#orderId").val()),
        orderNo: $("#orderNo").val(),
        ordersDate: new Date().toISOString(),
        tableId: Number($("#selectTable").val()),
        orderType: Number($("#selectOrderType").val()),
        status: 1,
        notes: $("#orderRemarks").val(),
        pax: Number($("#noOfCustomers").val()) || null,

        ordersNetAmount: Number($("#subTotal").text()) || 0,
        ordersDiscountAmount: Number($("#orderedDiscount").text()) || 0,
        ordersTaxAmount: Number($("#serviceCharge").text()) || 0,
        ordersNetAmountIncTax:
            (Number($("#totalAfterDiscount").text()) || 0) +
            (Number($("#serviceCharge").text()) || 0),
        userId: userData.userId,
        branchId: userData.branchId,
        mode: userData.mode,
        ordersTotalAmount: Number($("#grandTotal").text()) || 0,

        ordersDetails: details
    };
}



$("#update-order").on("click", function () {
    $('#update-order').prop('disabled', true);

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
                toastr.success("Order Updated Successfully");

                renderCart();

                setTimeout(() => {
                    window.location.href = getBaseUrl() + "Order/POS"
                }, 1000)
                $('#update-order').prop('disabled', false);

            }
            else {
                toastr.error(res.message);
                $('#update-order').prop('disabled', false);

            }
        },

        error: function () {
            toastr.error("Something went wrong");
            $('#update-order').prop('disabled', false);

        }
    });
});