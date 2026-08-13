$(document).on('click', '[data-bs-target="#billDetailModal"]', function () {

    let billId = $(this).data('bill-id');
    loadBillDetailByBillId(billId);

});




function loadBillDetailByBillId(billId) {

    ajaxGet({
        url: getBaseUrl() + 'Get-Bill-Details-By-BillId?BillId=' + billId,

        success: function (res) {

            if (!res.success)
                return toastr.error(res.message);

            const data = res.data;

            if (!data || data.length === 0)
                return toastr.error("Bill detail not found");


            const bill = data[0];

            const details = bill.billDetails || [];


            if (details.length === 0)
                return toastr.error("Payment detail not found");


            let html = "";

            details.forEach((detail, index) => {

                html += `
                    <tr>
                        <th width="35%">
                            Payment Method
                        </th>
                        <td>
                            ${detail.paymentName || "-"}
                        </td>
                    </tr>

                    <tr>
                        <th>
                            Amount
                        </th>
                        <td>
                            <span class="badge bg-success fs-6 px-3 py-2">
                                Rs. ${Number(detail.billSummaryAmount || 0).toFixed(2)}
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <th>
                            Remarks
                        </th>
                        <td>
                            ${detail.remarks || "-"}
                        </td>
                    </tr>

                    <tr>
                        <th>
                            Created Date
                        </th>
                        <td>
                            ${formatDateTime(detail.createdDate)}
                        </td>
                    </tr>

                    <tr>
                        <th>
                            Created By
                        </th>
                        <td>
                            ${detail.createdBy || "-"}
                        </td>
                    </tr>
                `;


                // separator between multiple payments
                if (index !== details.length - 1) {
                    html += `
                    <tr>
                        <td colspan="2">
                            <hr>
                        </td>
                    </tr>`;
                }

            });


            $("#billDetailPaymentBody").html(html);


            $("#billDetailModal").modal("show");
        }
    });
}

function formatDateTime(date) {

    if (!date)
        return "-";

    let d = new Date(date);

    return d.toLocaleString('en-US', {
        day: '2-digit',
        month: 'short',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}


$(document).on("click", ".btn-print-bill", function () {
    var $btn = $(this);
    var billId = $btn.data("bill-id");
    var orderId = $btn.data("order-id");
    var outletId = $btn.data("outlet-id"); // add data-outlet-id="@bill.OutletId" to the button

    setButtonLoading($btn, true);

    $.ajax({
        url: getBaseUrl() + "PrintBill",
        type: "POST",
        data: { billId: billId, orderId: orderId, outletId: 0 },
        success: function (response) {
            if (response.success) {
                toastr.success("Bill print job queued");
            } else {
                toastr.error(response.message || "Failed to queue print job");
            }
        },
        error: function (xhr) {
            handleAjaxError(xhr);
        },
        complete: function () {
            setButtonLoading($btn, false);
        }
    });
});