$(document).on('click', '[data-bs-target="#SupplierTransactionsHistoryModal"]', function () {

    let supplierId = $(this).data('supplier-id');
    let supplierName = $(this).data('supplier-name');
    loadSupplierTransactionsHistory(supplierId, supplierName);

});


function loadSupplierTransactionsHistory(id, supplierName) {

    ajaxGet({

        url: getBaseUrl() + 'GetSupplierTransactionHistory?SupplierId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const list = res.data.supplierTransactionHistoryDto;

            // Single, consistent read - the previous version declared this twice
            // (once as a plain number, then again inside the `else` branch as if it
            // were an object with a nested `.currentRunningBalance` property, which
            // was always undefined). It's a plain decimal from the second result set.
            const currentRunningBalance = res.data.supplierCurrentBalance.currentRunningBalance ?? 0;

            $("#tblSupplierHistoryBody").empty();
            $("#lblSupplierName").text(supplierName);

            if (!list || list.length == 0) {

                $("#tblSupplierHistoryBody").append(`
                    <tr>
                        <td colspan="8" class="text-center">
                            No transactions found.
                        </td>
                    </tr>`);

                $("#lblPayableAmount").text("Rs 0");
                $("#lblAdvanceAmount").text("Rs 0");

                return;
            }

            if (currentRunningBalance >= 0) {

                $("#lblPayableAmount").text("Rs " + currentRunningBalance.toFixed(2));
                $("#lblAdvanceAmount").text("Rs 0");

            } else {

                $("#lblPayableAmount").text("Rs 0");
                $("#lblAdvanceAmount").text("Rs " + Math.abs(currentRunningBalance).toFixed(2));

            }

            list.forEach(function (item) {

                let date = new Date(item.transactionDate)
                    .toLocaleDateString('en-US', {
                        month: 'short',
                        day: 'numeric'
                    });

                $("#tblSupplierHistoryBody").append(`

                    <tr>

                        <td>${date}</td>

                        <td>${item.transactionType}</td>

                        <td>${item.referenceNo}</td>

                        <td class="text-end">
                            ${item.purchaseAmount > 0 ? item.purchaseAmount.toFixed(2) : "-"}
                        </td>

                        <td class="text-end">
                            ${item.paymentAmount > 0 ? item.paymentAmount.toFixed(2) : "-"}
                        </td>

                        <td class="text-end fw-bold">
                            ${item.runningBalance.toFixed(2)}
                        </td>

                        <td>${item.paymentMethod ?? "-"}</td>

                        <td>${item.remarks ?? ""}</td>

                    </tr>

                `);

            });

        },

        error: function () {

            toastr.error("Failed to load data");

        }

    });

}
