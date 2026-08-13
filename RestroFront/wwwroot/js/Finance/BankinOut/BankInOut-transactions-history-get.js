$(document).on('click', '[data-bs-target="#BankInOutTransactionsHistoryModal"]', function () {

    let sourceMode = $(this).data('source-mode');
    let sourceId = $(this).data('source-id');
    let sourceName = $(this).data('source-name');
    loadBankInOutTransactionsHistory(sourceMode, sourceId, sourceName);

});


function loadBankInOutTransactionsHistory(sourceMode, sourceId, sourceName) {

    ajaxGet({

        url: getBaseUrl() + 'GetBankInOutHistory?SourceMode=' + sourceMode + '&SourceId=' + sourceId,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const list = res.data.bankInOutHistoryDto;
            const runningBalance = res.data.currentRunningBalance ?? 0;

            $("#tblBankInOutHistoryBody").empty();
            $("#lblBankInOutSourceName").text(sourceName ?? '');
            $("#lblBankInOutRunningBalance").text("Rs " + Math.abs(runningBalance).toFixed(2));

            if (list.length == 0) {

                $("#tblBankInOutHistoryBody").append(`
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

                $("#tblBankInOutHistoryBody").append(`

                    <tr>

                        <td>${date}</td>

                        <td>${item.bankName ?? "-"}</td>

                        <td>${item.bankInOutType}</td>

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
