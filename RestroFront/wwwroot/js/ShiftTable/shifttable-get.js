$(document).on('click', '[data-bs-target="#shiftOrderTable"]', function () {

    let orderId = $(this).data('order-shift-table-id');
    let isOccupied = false;
    $('#MapPopupOrderId').val(orderId);
    loadUnOccupiedTables(isOccupied);

});






function loadUnOccupiedTables(isOccupied) {

    ajaxGet({
        url: getBaseUrl() + 'GetUnOccupiedTables?IsOccupied=' + isOccupied,

        success: function (res) {

            if (res.success) {

                const data = res.data;
                let html = '';

                // create select
                html += `<select class="form-select" id="tableSelect">`;

                html += `<option value="">-- Select Table --</option>`;

                $.each(res.data, function (i, item) {
                    html += `<option value="${item.tableId}">
                        ${item.name} (Capacity: ${item.capacity})
                     </option>`;
                });

                html += `</select>`;

                $('.UnOccupiedtableLists').html(html);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}