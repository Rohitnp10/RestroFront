// function buildOrderPayload() {

//     let details = [];

//     cart.forEach(item => {
//         details.push({
//             menuId: item.id,
//             quantity: item.quantity,
//             unitPrice: item.price,
//             ordersNetAmount: item.price * item.quantity,
//             ordersTotalAmount: item.price * item.quantity
//         });
//     });

//     return {
//         ordersDate: new Date().toISOString(),
//         tableId: $("#selectTable").val(),
//         status: 1,
//         orderNo: "ORD-" + Date.now(),
//         notes: $("#orderRemarks").val(),
//         pax: $("#noOfCustomers").val(),
//         ordersNetAmount: parseFloat($("#subTotal").text()) || 0,
//         ordersDiscountAmount: parseFloat($("#orderdDiscount").val()) || 0,
//         ordersTaxAmount: parseFloat($("#serviceCharge").text()) || 0,
//         ordersNetAmountIncTax:(parseFloat($("#subTotal").text()) || 0) + (parseFloat($("#serviceCharge").text()) || 0),
//         ordersTotalAmount: parseFloat($("#grandTotal").text()) || 0,
//         ordersDetails: details
//     };
// }

function buildOrderPayload() {
    let details = [];

    // cart.forEach(item => {
    //     details.push({
    //         menuId: item.menuId,
    //         quantity: item.quantity,
    //         unitPrice: item.unitPrice,
    //         ordersNetAmount: item.unitPrice * item.quantity,
    //         ordersTotalAmount: item.unitPrice * item.quantity,
    //         remarks: item.remarks || "",

    //         menuVariationId: item.variation ? item.variation.menuVariationId : null,
    //         variationPrice: item.variation ? item.variation.price : 0,

    //         addons: item.addons.map(addon => ({
    //             menuAddonId: addon.menuAddonId,
    //             addonPrice: addon.price
    //         })),

    //         toppings: item.toppings.map(topping => ({
    //             menuToppingId: topping.menuToppingId,
    //             toppingPrice: topping.price
    //         }))
    //     });
    // });

    cart.forEach(item => {

        const unitPrice = Number(
            (isMenuVatInclusive ? item.unitPrice / 1.13 : item.unitPrice).toFixed(2)
        );

        const variationPrice = item.variation
            ? Number(
                (isMenuVatInclusive ? item.variation.price / 1.13 : item.variation.price).toFixed(2)
            )
            : 0;

        details.push({
            menuId: item.menuId,
            quantity: item.quantity,
            unitPrice: unitPrice,
            ordersNetAmount: Number((unitPrice * item.quantity).toFixed(2)),
            ordersTotalAmount: Number((unitPrice * item.quantity).toFixed(2)),
            remarks: item.remarks || "",

            menuVariationId: item.variation ? item.variation.menuVariationId : null,
            variationPrice: variationPrice,

            addons: item.addons.map(addon => ({
                menuAddonId: addon.menuAddonId,
                addonPrice: Number(
                    (isMenuVatInclusive ? addon.price / 1.13 : addon.price).toFixed(2)
                )
            })),

            toppings: item.toppings.map(topping => ({
                menuToppingId: topping.menuToppingId,
                toppingPrice: Number(
                    (isMenuVatInclusive ? topping.price / 1.13 : topping.price).toFixed(2)
                )
            }))
        });
    });

    return {
        ordersDate: new Date().toISOString(),
        tableId: Number($("#selectTable").val()),
        status: 1,
        orderType: Number($("#selectOrderType").val()),
        orderNo: "ORD-" + Date.now(),
        notes: $("#orderRemarks").val(),
        pax: Number($("#noOfCustomers").val()) || null,
        ordersNetAmount: Number($("#subTotal").text()) || 0,
        ordersDiscountAmount: Number($("#orderdDiscount").val()) || 0,
        ordersTaxAmount: Number($("#serviceCharge").text()) || 0,
        ordersNetAmountIncTax:
            (Number($("#totalAfterDiscount").text()) || 0) +
            (Number($("#serviceCharge").text()) || 0),
        ordersTotalAmount: Number($("#grandTotal").text()) || 0,
        userId: userData.userId,
        branchId: userData.branchId,
        mode: userData.mode,
        ordersDetails: details
    };
}


$("#confirm-order").on("click", function () {
    $('#confirm-order').prop('disabled', true);
    Loader.show("Saving...");     
    const model = buildOrderPayload();

    $.ajax({
        url: '/Order/Create',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(model),
        headers: {
            "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
        },
        success: function (res) {

            if (res.success) {
                // toastr.success("Order Saved Successfully");
                Toast.success("Order Added", "Order created successfully.");

                cart = [];
                renderCart();
                CalculateTotalAmount();
                showCartFooter();

                setTimeout(() => {
                    window.location.href = getBaseUrl()+ "Order/POS"
                }, 1000)
                $('#confirm-order').prop('disabled', false);
            }
            else {
                toastr.error(res.message);
                Loader.hide();     
                $('#confirm-order').prop('disabled', false);
            }
        },
        error: function () {
            toastr.error("Something went wrong");
            Loader.hide();     
            $('#confirm-order').prop('disabled', false);
        }
    });
});