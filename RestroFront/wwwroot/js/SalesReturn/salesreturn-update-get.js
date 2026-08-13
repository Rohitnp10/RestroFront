

$(document).on("input", ".returnQty", function () {

    let qty = parseInt($(this).val()) || 0;

    let max = parseInt($(this).data("max"));

    let price = parseFloat($(this).data("price"));

    if (qty > max) {

        qty = max;

        $(this).val(max);
        Toast.Error(`Max Quantity Allowed is ${qty}`);
    }

    if (qty < 0) {

        qty = 0;

        $(this).val(0);

    }

    $(this)

        .closest("tr")

        .find(".amount")

        .text((qty * price).toFixed(2));

});
