$(document).on('click', '[data-bs-target="#BankTransactionsHistoryModal"]', function () {

    let bankId = $(this).data('bank-id');
    let bankName = $(this).data('bank-name');
    loadBankTransactionsHistory(bankId, bankName);

});


function loadBankTransactionsHistory(id, bankName) {

    ajaxGet({
        url: getBaseUrl() + 'GetBankTransactionHistory?BankId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const list = res.data?.transactions || [];
            const currentRunningBalance =
                res.data?.currentBalance?.currentRunningBalance || 0;

            $("#tblBankHistoryBody").empty();
            $("#lblBankName").text(bankName);
            $("#lblBankCurrentBalance").text("Rs " + currentRunningBalance.toFixed(2));

            if (list.length === 0) {

                $("#tblBankHistoryBody").append(`
                    <tr>
                        <td colspan="7" class="text-center">
                            No transactions found.
                        </td>
                    </tr>
                `);

                $("#lblBankTotalIn").text("Rs 0.00");
                $("#lblBankTotalOut").text("Rs 0.00");

                return;
            }

            let totalIn = 0;
            let totalOut = 0;

            list.forEach(function (item) {

                const debit = Number(item.debitAmount || 0);
                const credit = Number(item.creditAmount || 0);
                const balance = Number(item.runningBalance || 0);

                totalIn += debit;
                totalOut += credit;

                const date = item.transactionDate
                    ? new Date(item.transactionDate).toLocaleDateString('en-US', {
                        year: 'numeric',
                        month: 'short',
                        day: 'numeric'
                    })
                    : "-";

                $("#tblBankHistoryBody").append(`
                    <tr>
                        <td>${date}</td>
                        <td>${item.transactionType ?? "-"}</td>
                        <td>${item.referenceNo ?? "-"}</td>
                        <td class="text-end">
                            ${debit > 0 ? debit.toFixed(2) : "-"}
                        </td>
                        <td class="text-end">
                            ${credit > 0 ? credit.toFixed(2) : "-"}
                        </td>
                        <td class="text-end fw-bold">
                            ${balance.toFixed(2)}
                        </td>
                        <td>${item.remarks ?? "-"}</td>
                    </tr>
                `);
            });

            $("#lblBankTotalIn").text("Rs " + totalIn.toFixed(2));
            $("#lblBankTotalOut").text("Rs " + totalOut.toFixed(2));
        },

        error: function () {
            toastr.error("Failed to load bank transaction history.");
        }
    });
}