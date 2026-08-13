$(document).on('click', '[data-bs-target="#mergeOrderTable"]', function () {

    // let orderId = $(this).data('order-merge-table-id');
    let orderId = $(this).attr('data-order-merge-table-id');
    $('#MapMergePopupOrderId').val(orderId);
    loadAllConfirmedOrders(orderId);
});






function loadAllConfirmedOrders(OrderId) {

    ajaxGet({
        url: getBaseUrl() + 'GetAllConfirmedOrders?OrderId=' + OrderId,

        success: function (res) {

            if (res.success) {

                const data = res.data;
                let html = '<div class="row g-2">';

                $.each(data, function (i, item) {

                    html += `
    <div class="col-md-6">
        <div class="card">
            <div class="card-body py-2">
                <div class="form-check">
                    <input class="form-check-input selectMergeOrder"
                           type="radio"
                           name="selectedOrder"
                           id="order_${item.ordersId}"
                           value="${item.ordersId}">

                    <label class="form-check-label w-100"
                           for="order_${item.ordersId}">
                        <strong>${item.orderNo}</strong>
                        <span class="float-centered">${item.tableName}</span>
                    </label>
                </div>
            </div>
        </div>
    </div>`;
                });

                html += '</div>';

                $('.OrdersLists').html(html);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}


$(document).on('click', '.selectMergeOrder', function () {
    $("#btnMergeTableSave").prop("disabled", false);
    var selectedOrderId = $(this).val();
    $('#MapMergeSelectedOrderId').val(selectedOrderId);
});