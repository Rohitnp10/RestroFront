$(document).on('click', '[data-bs-target="#splitOrderTable"]', function () {

    let orderId = $(this).data('order-split-id');
    $('#MapSplitPopupOrderId').val(orderId);
    loadOrderInfoByOrderId(orderId);

});






function loadOrderInfoByOrderId(orderId) {

    ajaxGet({
        url: getBaseUrl() + 'GetOrderDetailsByOrderIdForOrderCancel?OrderId=' + orderId,

        success: function (res) {

            if (!res.success)
                return toastr.error(res.message);

            const data = res.orderData;

            buildSplitOrderUI(data);
            bindTableDropdown(res.filterTable.items);
        }
    });
}


function bindTableDropdown(tables, currentTableId) {

    let html = `<option value="">-- Select Table --</option>`;

    tables.forEach(t => {

        html += `
            <option value="${t.tableId}" 
                    ${t.tableId === currentTableId ? "selected" : ""}
                    ${t.isOccupied ? "disabled" : ""}>
                ${t.name} ${t.isOccupied ? "(Occupied)" : ""}
            </option>
        `;
    });

    $('#splitTableSelect').html(html);
}


function buildSplitOrderUI(data) {

    let html = `
    <div class="card border-0 shadow-sm">

        <div class="card-header bg-light">

            <div class="form-check">
                <input class="form-check-input"
                       type="checkbox"
                       id="chkSelectAll">

                <label class="form-check-label fw-bold">
                    Select All
                </label>
            </div>

        </div>

        <div class="table-responsive">

            <table class="table table-hover align-middle mb-0">

                <thead class="table-light">
                    <tr>
                        <th width="50"></th>
                        <th>Item</th>
                        <th width="180">Qty</th>
                        <th width="150" class="text-end">Amount</th>
                    </tr>
                </thead>

                <tbody>
    `;

    data.orderDetails.forEach(detail => {

        const variations = data.variations
            .filter(x => x.ordersDetailId === detail.ordersDetailId);

        const addons = data.addons
            .filter(x => x.ordersDetailId === detail.ordersDetailId);

        const toppings = data.toppings
            .filter(x => x.ordersDetailId === detail.ordersDetailId);

        let tags = '';

        variations.forEach(v => {
            tags += `
                <span class="badge bg-primary me-1">
                    ${v.menuVariationName}
                </span>`;
        });

        addons.forEach(a => {
            tags += `
                <span class="badge bg-success me-1">
                    ${a.menuAddonName}
                </span>`;
        });

        toppings.forEach(t => {
            tags += `
                <span class="badge bg-warning text-dark me-1">
                    ${t.toppingName}
                </span>`;
        });

        html += `
        <tr class="split-row"
            data-orderdetailid="${detail.ordersDetailId}"
            data-unitprice="${detail.unitPrice}"
            data-maxqty="${detail.quantity}">

            <td>

                <input type="checkbox"
                       class="form-check-input split-checkbox">

            </td>

            <td>

                <div class="fw-semibold">
                    ${detail.menuName}
                </div>

                <div class="mt-1">
                    ${tags}
                </div>

            </td>

            <td>

                <div class="input-group input-group-sm qty-control">

                    <button class="btn btn-outline-secondary btn-decrease"
                            disabled>
                        -
                    </button>

                    <input type="text"
                           class="form-control text-center split-qty"
                           value="1"
                           readonly>

                    <button class="btn btn-outline-secondary btn-increase">
                        +
                    </button>

                </div>

                <small class="text-muted">
                    Max: ${detail.quantity}
                </small>

            </td>

            <td class="text-end">

                <span class="fw-bold row-amount">
                    ${detail.unitPrice}
                </span>

            </td>

        </tr>
        `;
    });

    html += `
                </tbody>
            </table>

        </div>

        <div class="card-footer">

            <div class="d-flex justify-content-end">

                <h5 class="mb-0">
                    Total :
                    Rs <span id="splitGrandTotal">0.00</span>
                </h5>

            </div>

        </div>

    </div>
    `;

    $('.SplitOrdersLists').html(html);
}


$(document).on('click', '.btn-increase', function () {

    const row = $(this).closest('tr');

    if (!row.find('.split-checkbox').prop('checked'))
        return;

    let qty = parseInt(row.find('.split-qty').val());

    const maxQty = parseInt(row.data('maxqty'));

    if (qty >= maxQty)
        return;

    qty++;

    row.find('.split-qty').val(qty);

    row.find('.btn-decrease')
        .prop('disabled', qty <= 1);

    row.find('.btn-increase')
        .prop('disabled', qty >= maxQty);

    row.find('.row-amount')
        .text(calculateAmount(row));

    updateTotal();
});



$(document).on('click', '.btn-decrease', function () {

    const row = $(this).closest('tr');

    if (!row.find('.split-checkbox').prop('checked'))
        return;

    let qty = parseInt(row.find('.split-qty').val());

    if (qty <= 1)
        return;

    qty--;

    row.find('.split-qty').val(qty);

    row.find('.btn-decrease')
        .prop('disabled', qty <= 1);

    row.find('.btn-increase')
        .prop('disabled', false);

    row.find('.row-amount')
        .text(calculateAmount(row));

    updateTotal();
});

//
$(document).on('change', '.split-checkbox', function () {

    const row = $(this).closest('tr');

    if ($(this).is(':checked')) {

        // enable default qty logic if needed
        row.find('.btn-decrease').prop('disabled', false);

        // recalc row amount (just in case)
        const amount = calculateAmount(row);
        row.find('.row-amount').text(amount);

    } else {

        // reset row amount when unchecked
        row.find('.row-amount').text('0.00');
    }

    updateTotal();
});

$(document).on('change', '#chkSelectAll', function () {

    const checked = $(this).prop('checked');

    $('.split-checkbox').prop('checked', checked);

    $('.split-row').each(function () {

        const row = $(this);

        if (checked) {

            row.find('.row-amount')
                .text(calculateAmount(row));
        }
        else {

            row.find('.row-amount')
                .text('0.00');
        }
    });

    updateTotal();
});


function calculateAmount(row) {

    const qty = parseInt(
        row.find('.split-qty').val()
    );

    const price = parseFloat(
        row.data('unitprice')
    );

    return (qty * price).toFixed(2);
}

function updateTotal() {

    let total = 0;

    $('.split-row').each(function () {

        const row = $(this);

        if (!row.find('.split-checkbox').prop('checked'))
            return;

        total += parseFloat(
            row.find('.row-amount').text()
        );
    });

    $('#splitGrandTotal').text(
        total.toFixed(2)
    );
}


