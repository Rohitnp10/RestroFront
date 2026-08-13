// Fallback in case round2 isn't already defined in site-helper.js
if (typeof round2 !== 'function') {
    function round2(value) {
        return Math.round((parseFloat(value) || 0) * 100) / 100;
    }
}

function calculatePurchaseTotals() {

    // Raw (unrounded) inputs - round only once, at the end, to avoid compounding rounding errors
    const quantity = parseFloat($('#Quantity').val()) || 0;
    const unitPrice = parseFloat($('#UnitPrice').val()) || 0;
    const discountAmount = parseFloat($('#DiscountAmount').val()) || 0;
    const taxAmount = parseFloat($('#TaxAmount').val()) || 0;
    const paidAmount = parseFloat($('#PaidAmount').val()) || 0;

    const subTotal = quantity * unitPrice;
    const totalAmount = subTotal - discountAmount + taxAmount;
    const dueAmount = totalAmount - paidAmount;

    $('#SubTotal').val(round2(subTotal));
    $('#TotalAmount').val(round2(totalAmount));
    $('#DueAmount').val(round2(dueAmount));
}

$(document).on('input', '#Quantity, #UnitPrice, #DiscountAmount, #TaxAmount, #PaidAmount', function () {
    calculatePurchaseTotals();
});

$(document).ready(function () {

    $('#btnSupplierPurchaseSave').on('click', function () {

        savePurchase();
    });

});

function savePurchase() {

    const btn = $('#btnSupplierPurchaseSave');

    if (!$('#CreateSupplierPurchaseForm').valid()) {

        console.log($('#CreateSupplierPurchaseForm').validate().errorList);

        return;
    }

    calculatePurchaseTotals();

    const form = document.getElementById('CreateSupplierPurchaseForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'SupplierPurchase/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'SupplierPurchase';

                }, 1000);
            }
            else {

                toastr.error(response.message);
            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}
