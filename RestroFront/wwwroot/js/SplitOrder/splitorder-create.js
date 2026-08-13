$('#btnSplitTableSave').click(function () {

    let items = [];

    $('.split-row').each(function () {

        const row = $(this);

        if (!row.find('.split-checkbox').prop('checked'))
            return;

        items.push({
            ordersDetailId: parseInt(row.data('orderdetailid')),
            quantity: parseInt(row.find('.split-qty').val())
        });
    });

    if (items.length === 0) {
        toastr.warning("Select at least one item");
        return;
    }

    const payload = {
        parentOrderId: parseInt($('#MapSplitPopupOrderId').val()),
        tableId: parseInt($('#splitTableSelect').val()),
        items: items
    };

    $.ajax({
        url: '/Order/SplitOrder',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(payload),
        success: function (res) {

            if (res.success) {
                toastr.success("Order split successfully");
                location.reload();
            } else {
                toastr.error(res.message);
            }
        },
        error: function () {
            toastr.error("Split failed");
        }
    });
});