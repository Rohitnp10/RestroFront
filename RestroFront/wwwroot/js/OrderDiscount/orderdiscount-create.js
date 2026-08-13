$(document).ready(function () {


    $('#btnAddDiscount').on('click', function () {

        saveOrderDiscount();
    });

});

function getAmount(selector) {

    return parseFloat(
        $(selector)
            .text()
            .replace("Rs", "")
            .replace(/,/g, "")
            .trim()
    ) || 0;
}

function saveOrderDiscount() {
    $('#btnAddDiscount').prop('disabled', true);

    const btn = $('#btnAddDiscount');

    const orderId = parseInt($("#MapOrderDiscountPopupId").val());

    if (!orderId || orderId <= 0) {

        toastr.error("Invalid Order");
        return;
    }

    const model = {

        orderId: orderId,

        subTotalAmount: getAmount("#DiscountModalOrderSubTotalAmount"),

        discountAmount: getAmount("#DiscountModalOrderDiscountAmount"),

        taxableAmount: getAmount("#DiscountModalOrdertaxableAmount"),

        taxAmount: getAmount("#DiscountModalOrderTaxTotalAmount"),

        grandTotalAmount: getAmount("#DiscountModalOrderPoupTotalAmount"),

        userId: userData.userId,

        branchId: userData.branchId,
        mode: userData.mode
    };

    setButtonLoading(btn, true);

    $.ajax({
        url: getBaseUrl() + 'UpdateOrderByOrderId',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(model),

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(function () {

                    window.location.href =
                        getBaseUrl() + 'Order/Pos';

                }, 1000);

                $('#btnAddDiscount').prop('disabled', false);
            }
            else {

                Toast.error(response.message);
            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $('#btnAddDiscount').prop('disabled', false);
        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}