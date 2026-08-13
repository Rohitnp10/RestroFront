$(document).on('click', '[data-bs-target="#CashInOutTransactionsHistoryModal"]', function () {

    let sourceMode = $(this).data('source-mode');
    let sourceId = $(this).data('source-id');
    let sourceName = $(this).data('source-name');
    loadCashInOutTransactionsHistory(sourceMode, sourceId, sourceName);

});


function loadCashInOutTransactionsHistory(sourceMode, sourceId, sourceName) {

    ajaxGet({

        url: getBaseUrl() + 'GetCashInOutHistory?SourceMode=' + sourceMode + '&SourceId=' + sourceId,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const list = res.data.cashInOutHistoryDto;
            const runningBalance = res.data.currentRunningBalance ?? 0;

            $("#tblCashInOutHistoryBody").empty();
            $("#lblCashInOutSourceName").text(sourceName ?? '');
            $("#lblCashInOutRunningBalance").text("Rs " + Math.abs(runningBalance).toFixed(2));

            if (list.length == 0) {

                $("#tblCashInOutHistoryBody").append(`
                    <tr>
                        <td colspan="6" class="text-center">
                            No transactions found.
                        </td>
                    </tr>`);

                return;
            }

            list.forEach(function (item) {

                let date = new Date(item.date)
                    .toLocaleDateString('en-US', {
                        month: 'short',
                        day: 'numeric'
                    });

                $("#tblCashInOutHistoryBody").append(`

                    <tr>

                        <td>${date}</td>

                        <td>${item.cashInOutType}</td>

                        <td>${item.paymentTransactionType}</td>

                        <td class="text-end">${item.amount.toFixed(2)}</td>

                        <td class="text-end fw-bold">${item.runningBalance.toFixed(2)}</td>

                        <td>${item.description ?? ""}</td>

                    </tr>

                `);

            });

        },

        error: function () {

            toastr.error("Failed to load data");

        }

    });

}
