$(document).on('click', '[data-bs-target="#posaddDiscountModal"]', function () {

    // let orderId = $(this).data('order-discount-id');
    let orderId = $(this).attr('data-order-discount-id');
    $('#MapOrderDiscountPopupId').val(orderId);

    // Reset controls
    $("#discountValue").val(0).prop("disabled", true);
    $("#btnAddDiscount").prop("disabled", true);


    loadOrderDiscountModalById(orderId);

});






function loadOrderDiscountModalById(orderId) {

    ajaxGet({
        url: getBaseUrl() + 'GetOrderByOrderId?OrderId=' + orderId,

        success: function (res) {

            if (res.success) {

                subTotalAmount = parseFloat(res.data.ordersNetAmount || 0);
                let taxable = Number(subTotalAmount - res.data.ordersDiscountAmount);
                $("#DiscountModalOrderSubTotalAmount").text(`Rs ${subTotalAmount.toFixed(2)}`);
                $("#DiscountModalOrderDiscountAmount").text(`Rs ${(res.data.ordersDiscountAmount || 0).toFixed(2)}`);
                $("#DiscountModalOrdertaxableAmount").text(`Rs ${(taxable || 0).toFixed(2)}`);
                $("#DiscountModalOrderTaxTotalAmount").text(`Rs ${(res.data.ordersTaxAmount || 0).toFixed(2)}`);
                $("#DiscountModalOrderPoupTotalAmount").text(`Rs ${(res.data.ordersTotalAmount || 0).toFixed(2)}`);
                $("#InitialOrderTotalAmount").val(res.data.ordersTotalAmount || 0);
                



               // calculateDiscount();

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}


$(document).on('change', 'input[name="discountType"]', function () {

    $("#discountValue").prop("disabled", false).focus();
    $("#btnAddDiscount").prop("disabled", false);

    //calculateDiscount();
});




$(document).on('input', '#discountValue', function () {

    calculateDiscount();
    // if (Number($("#discountValue").val()) === 0) {
    //     Toast.error("Entered Value must be greater than 0.");
    // }

});



// function calculateDiscount() {

//     let discountType = $('input[name="discountType"]:checked').val();
//     let enteredValue = parseFloat($("#discountValue").val()) || 0;
//     let displayDiscountAmt = parseFloat(enteredValue/1.13);
//     let discountAmount = 0;

//     // Amount Discount
//     if (discountType === "Amount") {

//         discountAmount = enteredValue;

//         if (discountAmount > subTotalAmount) {
//             discountAmount = subTotalAmount;

//             $("#discountValue").val(subTotalAmount.toFixed(2));

//             toastr.warning("Discount amount cannot be greater than subtotal.");
//         }
//     }

//     // Percentage Discount
//     else {

//         if (enteredValue > 100) {

//             enteredValue = 100;
//             $("#discountValue").val(100);

//             toastr.warning("Discount percentage cannot exceed 100%.");
//         }

//         discountAmount = (subTotalAmount * enteredValue) / 100;
//     }

//     // Taxable
//     let taxableAmount = subTotalAmount - discountAmount;

//     if (taxableAmount < 0) {
//         taxableAmount = 0;
//     }

//     // Tax = 13%
//     let taxAmount = taxableAmount * 0.13;

//     // Grand Total
//     let grandTotal = taxableAmount + taxAmount;

//     // Bind Values
//     $("#DisplayDiscountAmountInput").text(`Rs ${displayDiscountAmt.toFixed(2)}`);
//     $("#DiscountModalOrderDiscountAmount").text(`Rs ${discountAmount.toFixed(2)}`);
//     $("#DiscountModalOrdertaxableAmount").text(`Rs ${taxableAmount.toFixed(2)}`);
//     $("#DiscountModalOrderTaxTotalAmount").text(`Rs ${taxAmount.toFixed(2)}`);
//     $("#DiscountModalOrderPoupTotalAmount").text(`Rs ${grandTotal.toFixed(2)}`);
// }


function calculateDiscount() {

    let discountType = $('input[name="discountType"]:checked').val();
    let enteredValue = parseFloat($("#discountValue").val()) || 0;

    let discountAmount = 0;      // Taxable discount (used for calculations)
    let displayDiscountAmt = 0;  // Discount shown to user
    let taxableAmount = 0;
    let taxAmount = 0;
    let grandTotal = 0;

    // =========================
    // VAT ENABLED
    // =========================
    if (isVat) {

        if (discountType === "Amount") {

            if (isMenuVatInclusive) {

                // Total shown to user (VAT inclusive)
                const popupTotal = Number(
                    $("#DiscountModalOrderPoupTotalAmount")
                        .text()
                        .replace(/rs\s*/i, "")
                        .replace(/,/g, "")
                        .trim()
                );

                displayDiscountAmt = enteredValue;

                if (displayDiscountAmt > popupTotal) {

                    displayDiscountAmt = popupTotal;

                    $("#discountValue").val(displayDiscountAmt.toFixed(2));

                    toastr.warning("Discount amount cannot be greater than total amount.");
                }

                // Convert inclusive discount -> taxable discount
                discountAmount = displayDiscountAmt / 1.13;
                displayDiscountAmt = discountAmount;
            }
            else {

                discountAmount = enteredValue;

                if (discountAmount > subTotalAmount) {

                    discountAmount = subTotalAmount;

                    $("#discountValue").val(discountAmount.toFixed(2));

                    toastr.warning("Discount amount cannot be greater than subtotal.");
                }

                displayDiscountAmt = discountAmount/1.13;
            }
        }
        else {

            if (enteredValue > 100) {

                enteredValue = 100;

                $("#discountValue").val(100);

                toastr.warning("Discount percentage cannot exceed 100%.");
            }

            // Percentage is always calculated on taxable subtotal
            discountAmount = (subTotalAmount * enteredValue) / 100;

            if (isMenuVatInclusive) {
                // Show discount including VAT
                displayDiscountAmt = discountAmount * 1.13;
            }
            else {
                displayDiscountAmt = discountAmount;
            }
        }

        taxableAmount = subTotalAmount - discountAmount;

        if (taxableAmount < 0)
            taxableAmount = 0;

        taxAmount = taxableAmount * 0.13;

        grandTotal = taxableAmount + taxAmount;

        $("#DiscountModalOrderDiscountAmount").text(`Rs ${displayDiscountAmt.toFixed(2)}`);
        $("#DiscountModalOrdertaxableAmount").text(`Rs ${taxableAmount.toFixed(2)}`);
        $("#DiscountModalOrderTaxTotalAmount").text(`Rs ${taxAmount.toFixed(2)}`);
        $("#DiscountModalOrderPoupTotalAmount").text(`Rs ${grandTotal.toFixed(2)}`);
    }

    // =========================
    // VAT DISABLED
    // =========================
    else {

        if (discountType === "Amount") {

            discountAmount = enteredValue;

            if (discountAmount > subTotalAmount) {

                discountAmount = subTotalAmount;

                $("#discountValue").val(discountAmount.toFixed(2));

                toastr.warning("Discount amount cannot be greater than subtotal.");
            }
        }
        else {

            if (enteredValue > 100) {

                enteredValue = 100;

                $("#discountValue").val(100);

                toastr.warning("Discount percentage cannot exceed 100%.");
            }

            discountAmount = (subTotalAmount * enteredValue) / 100;
        }

        taxableAmount = subTotalAmount - discountAmount;

        if (taxableAmount < 0)
            taxableAmount = 0;

        taxAmount = 0;
        grandTotal = taxableAmount;

        $("#DiscountModalOrderDiscountAmount").text(`Rs ${discountAmount.toFixed(2)}`);
        $("#DiscountModalOrdertaxableAmount").text(`Rs ${taxableAmount.toFixed(2)}`);
        $("#DiscountModalOrderTaxTotalAmount").text(`Rs 0.00`);
        $("#DiscountModalOrderPoupTotalAmount").text(`Rs ${grandTotal.toFixed(2)}`);
    }
}