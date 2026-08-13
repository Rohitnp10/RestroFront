if (typeof round2 !== 'function') {
    function round2(value) {
        return Math.round((parseFloat(value) || 0) * 100) / 100;
    }
}

function calculateUpdatePurchaseTotals() {

    const quantity = parseFloat($('#UpdateQuantity').val()) || 0;
    const unitPrice = parseFloat($('#UpdateUnitPrice').val()) || 0;
    const discountAmount = parseFloat($('#UpdateDiscountAmount').val()) || 0;
    const taxAmount = parseFloat($('#UpdateTaxAmount').val()) || 0;
    const paidAmount = parseFloat($('#UpdatePaidAmount').val()) || 0;

    const subTotal = quantity * unitPrice;
    const totalAmount = subTotal - discountAmount + taxAmount;
    const dueAmount = totalAmount - paidAmount;

    $('#UpdateSubTotal').val(round2(subTotal));
    $('#UpdateTotalAmount').val(round2(totalAmount));
    $('#UpdateDueAmount').val(round2(dueAmount));
}

$(document).on('input', '#UpdateQuantity, #UpdateUnitPrice, #UpdateDiscountAmount, #UpdateTaxAmount, #UpdatePaidAmount', function () {
    calculateUpdatePurchaseTotals();
});

$(document).ready(function () {

    $('#btnSupplierPurchaseUpdate').click(function () {

        updatePurchase();
    });

});

function updatePurchase() {

    const btn = $('#btnSupplierPurchaseUpdate');

    calculateUpdatePurchaseTotals();

    const form = document.getElementById('UpdateSupplierPurchaseForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'SupplierPurchase/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'SupplierPurchase';
                }, 1000);

            } else {
                toastr.error(res.message);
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
