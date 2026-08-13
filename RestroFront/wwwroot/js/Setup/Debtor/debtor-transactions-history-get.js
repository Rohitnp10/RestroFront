$(document).on('click', '[data-bs-target="#DebtorTransactionsHistoryModal"]', function () {

    let debtorId = $(this).data('debtor-id');
    let debtorName = $(this).data('debtor-name');
    loadDebtorTransactionsHistory(debtorId, debtorName);

});


function loadDebtorTransactionsHistory(id, debtorName) {

    ajaxGet({

        url: getBaseUrl() + 'GetDebtorTransactionHistory?DebtorId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            // usp_GetDebtorTransactionHistory now returns two result sets:
            //   1) the row-by-row ledger (optionally windowed by @FromDate/@ToDate)
            //   2) currentRunningBalance - the true current balance, always unaffected
            //      by any date filter applied to result set 1.
            // Previously this used the last row's runningBalance, which would be wrong
            // whenever a date filter trimmed the list. Prefer the dedicated value; fall
            // back to the last row only if the controller hasn't been updated yet.
            const list = res.data.debtorTransactionHistoryDto ?? res.data;

            $("#tblDebtorHistoryBody").empty();

            if (!list || list.length == 0) {

                $("#tblDebtorHistoryBody").append(`
                    <tr>
                        <td colspan="7" class="text-center">
                            No transactions found.
                        </td>
                    </tr>`);

                $("#lblDueAmount").text("Rs 0");
                $("#lblAdvanceAmount").text("Rs 0");

                return;
            }

            $("#lblDebtorName").text(debtorName);

            const currentRunningBalance =
                res.data.currentRunningBalance ?? list[list.length - 1].runningBalance;

            if (currentRunningBalance >= 0) {

                $("#lblDueAmount").text("Rs " + currentRunningBalance.toFixed(2));
                $("#lblAdvanceAmount").text("Rs 0");

            } else {

                $("#lblDueAmount").text("Rs 0");
                $("#lblAdvanceAmount").text("Rs " + Math.abs(currentRunningBalance).toFixed(2));

            }

            list.forEach(function (item) {

                let date = new Date(item.transactionDate)
                    .toLocaleDateString('en-US', {
                        month: 'short',
                        day: 'numeric'
                    });

                $("#tblDebtorHistoryBody").append(`

                    <tr>

                        <td>${date}</td>

                        <td>${item.transactionType}</td>

                        <td>${item.referenceNo}</td>

                        <td class="text-end">
                            ${item.debitAmount > 0 ? item.debitAmount.toFixed(2) : "-"}
                        </td>

                        <td class="text-end">
                            ${item.creditAmount > 0 ? item.creditAmount.toFixed(2) : "-"}
                        </td>

                        <td class="text-end fw-bold">
                            ${item.runningBalance.toFixed(2)}
                        </td>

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
