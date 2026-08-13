$(document).ready(function () {
    const today = new Date().toISOString().split('T')[0];
    $('#dpBankReportDate').val(today);
    loadBankReport(today);
});

$(document).on('click', '#btnLoadBankReport', function () {

    let reportDate = $('#dpBankReportDate').val();

    if (!reportDate) {
        toastr.error("Please select a date.");
        return;
    }

    loadBankReport(reportDate);

});

$(document).on('click', '#btnPrintBankHtml', function () {

    let reportDate = $('#dpBankReportDate').val();

    if (!reportDate) {
        toastr.error("Please select a date.");
        return;
    }

    let url = getBaseUrl() + 'Bank-Report/Print-Html?ReportDate=' + reportDate;
    window.open(url, '_blank');

});

$(document).on('click', '#btnPrintBankPdf', function () {

    let reportDate = $('#dpBankReportDate').val();

    if (!reportDate) {
        toastr.error("Please select a date.");
        return;
    }

    let url = getBaseUrl() + 'Bank-Report/Print-Pdf?ReportDate=' + reportDate;
    window.open(url, '_blank');

});

function loadBankReport(reportDate) {

    ajaxGet({

        url: getBaseUrl() + 'GetBankReport?ReportDate=' + reportDate,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const summaryList = res.data.summary;          // [{ bankId, bankName, openingBalance, totalBankIn, totalBankOut, closingBalance }]
            const transactions = res.data.transactions;     // [{ bankId, bankName, txnDate, particulars, bankIn, bankOut, remarks }]

            const $accordion = $("#accordionBankReport");
            $accordion.empty();

            if (!summaryList || summaryList.length == 0) {
                $accordion.append(`<div class="text-center text-muted p-4">No bank transactions found for this date.</div>`);
                return;
            }

            // Group flat transaction list by bankId, once, up front.
            const grouped = {};
            transactions.forEach(function (t) {
                if (!grouped[t.bankId]) grouped[t.bankId] = [];
                grouped[t.bankId].push(t);
            });

            summaryList.forEach(function (bank, idx) {

                const bankTxns = grouped[bank.bankId] || [];
                const collapseId = "collapseBank" + bank.bankId;
                const headingId = "headingBank" + bank.bankId;
                const expanded = idx === 0;   // first bank open by default

                let rowsHtml = "";

                if (bankTxns.length === 0) {
                    rowsHtml = `<tr><td colspan="4" class="text-center">No transactions.</td></tr>`;
                } else {
                    bankTxns.forEach(function (t) {
                        rowsHtml += `
                            <tr>
                                <td>${t.particulars}</td>
                                <td class="text-end">${t.bankIn > 0 ? t.bankIn.toFixed(2) : "-"}</td>
                                <td class="text-end">${t.bankOut > 0 ? t.bankOut.toFixed(2) : "-"}</td>
                                <td>${t.remarks ?? ""}</td>
                            </tr>`;
                    });
                }

                const accordionItem = `
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="${headingId}">
                            <button class="accordion-button ${expanded ? "" : "collapsed"}" type="button"
                                    data-bs-toggle="collapse" data-bs-target="#${collapseId}"
                                    aria-expanded="${expanded}" aria-controls="${collapseId}">
                                <div class="d-flex justify-content-between w-100 me-3">
                                    <span class="fw-bold">${bank.bankName}</span>
                                    <span class="small text-muted">
                                        Opening: Rs ${bank.openingBalance.toFixed(2)}
                                        &nbsp;|&nbsp; In: <span class="text-success">Rs ${bank.totalBankIn.toFixed(2)}</span>
                                        &nbsp;|&nbsp; Out: <span class="text-danger">Rs ${bank.totalBankOut.toFixed(2)}</span>
                                        &nbsp;|&nbsp; Closing: Rs ${bank.closingBalance.toFixed(2)}
                                    </span>
                                </div>
                            </button>
                        </h2>
                        <div id="${collapseId}" class="accordion-collapse collapse ${expanded ? "show" : ""}"
                             aria-labelledby="${headingId}" data-bs-parent="#accordionBankReport">
                            <div class="accordion-body p-2">
                                <table class="table table-sm table-bordered mb-0">
                                    <thead class="table-light">
                                        <tr>
                                            <th>Particulars</th>
                                            <th class="text-end">Bank In</th>
                                            <th class="text-end">Bank Out</th>
                                            <th>Remarks</th>
                                        </tr>
                                    </thead>
                                    <tbody>${rowsHtml}</tbody>
                                </table>
                            </div>
                        </div>
                    </div>`;

                $accordion.append(accordionItem);

            });

        },

        error: function () {

            toastr.error("Failed to load data");

        }

    });

}
