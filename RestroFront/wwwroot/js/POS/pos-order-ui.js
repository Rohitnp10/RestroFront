// Parent checkbox -> Child checkboxes


$(document).on('change', '.PosOrderDetailLists', function () {

    var isChecked = $(this).is(':checked');

    $('.pos-order-row-details').each(function () {

        var statusName = $(this).data('order-status-name');

        if (statusName == "Processing") {
            $(this).find('.orders-items').prop('checked', isChecked);
        }
    });
    updateSelectedUI();

});


$(document).on('change', '.orders-items', function () {

    var selectedOrderDetailIds = []; 

    $('.pos-order-row-details').each(function () {

        if ($(this).find('.orders-items').is(':checked')) {
            selectedOrderDetailIds.push($(this).data('order-detail-id'));
        }

    });

    if (selectedOrderDetailIds.length > 0) {
        $(".pay-btn").hide();
        $(".add-btn").hide();
        $(".add-deliver-items-btn").show();
    } else {
        $(".pay-btn").show();
        $(".add-btn").show();
        $(".add-deliver-items-btn").hide();
    }

    console.log(selectedOrderDetailIds);
});



function updateSelectedUI() {

    var selectedOrderDetailIds = $('.orders-items:checked').map(function () {
        return $(this).closest('.pos-order-row-details').data('order-detail-id');
    }).get();

    if (selectedOrderDetailIds.length > 0) {
        $(".pay-btn").hide();
        $(".add-btn").hide();
        $(".add-deliver-items-btn").show();
    } else {
        $(".pay-btn").show();
        $(".add-btn").show();
        $(".add-deliver-items-btn").hide();
    }

    console.log(selectedOrderDetailIds);
}
// // Child checkbox -> Parent checkbox
// $(document).on('change', '.orders-items', function () {

//     var totalEligible = $('.pos-order-row').filter(function () {
//         return $(this).data('order-status-id') == "Processing";
//     }).length;

//     var checkedEligible = $('.pos-order-row').filter(function () {
//         return $(this).data('order-status-id') == "Processing" &&
//             $(this).find('.orders-items').is(':checked');
//     }).length;

//     $('.PosOrderDetailLists').prop(
//         'checked',
//         totalEligible > 0 && totalEligible === checkedEligible
//     );

// });



// Pulls live totals into an on-page modal — call this every time an item is added/removed
function showBillPreview(orderId) {
    ajaxGet(`/BillPreview/GetJson?orderId=${orderId}`, function (data) {
        if (!data) return;

        let rows = '';
        data.items.forEach(function (item) {
            rows += `<tr>
                <td>${item.description}</td>
                <td class="text-end">${item.quantity}</td>
                <td class="text-end">${item.rate.toFixed(2)}</td>
                <td class="text-end">${item.amount.toFixed(2)}</td>
            </tr>`;
        });

        $('#billPreviewBody').html(rows);
        $('#billPreviewSubTotal').text(data.subTotal.toFixed(2));
        $('#billPreviewDiscount').text(data.discount.toFixed(2));
        $('#billPreviewTax').text(data.vat.toFixed(2));
        $('#billPreviewTotal').text(data.total.toFixed(2));

        $('#billPreviewModal').modal('show');
    });
}

// Opens the 80mm-styled preview in a small window and triggers the browser print dialog
// function printBillPreview(orderId) {
//     window.open(`/BillPreview/Print/${orderId}`, '_blank', 'width=380,height=600');
// }

$("#btn-estimate-bill").on('click', function () {
    let orderId = $(this).data('order-id');
    window.open(`/BillPreview/Print/${orderId}`, '_blank', 'width=380,height=600');
})