$(document).ready(function () {
    const today = new Date().toISOString().split('T')[0];
    loadDayBookReport(today);
    $('#dpDayBookDate').val(today);
});

$(document).on('click', '#btnPrintHtml', function () {

    let reportDate = $('#dpDayBookDate').val();

    if (!reportDate) {
        toastr.error("Please select a date.");
        return;
    }

    // Opens the standalone print view in a new tab - browser handles printing.
    let url = getBaseUrl() + 'Day-Book-Report/Print-Html?ReportDate=' + reportDate;
    window.open(url, '_blank');

});

$(document).on('click', '#btnPrintPdf', function () {

    let reportDate = $('#dpDayBookDate').val();

    if (!reportDate) {
        toastr.error("Please select a date.");
        return;
    }

    // Full page navigation (not ajax) - lets the browser handle the
    // "application/pdf" file response as a normal download/inline PDF.
    let url = getBaseUrl() + 'Day-Book-Report/Print-Pdf?ReportDate=' + reportDate;
    window.open(url, '_blank');

});

$(document).on('click', '#btnLoadDayBook', function () {

    let reportDate = $('#dpDayBookDate').val();

    if (!reportDate) {
        toastr.error("Please select a date.");
        return;
    }

    loadDayBookReport(reportDate);

});

function loadDayBookReport(reportDate) {

    ajaxGet({

        url: getBaseUrl() + 'GetDayBookReport?ReportDate=' + reportDate,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const summary = res.data.summary;   // { openingBalance, totalCashIn, totalCashOut, totalCreditPay, closingBalance }
            const list = res.data.transactions;      // [{ txnDate, particulars, refNo, cashIn, cashOut, creditPay }]

            $("#lblOpeningBalance").text("Rs " + summary.openingBalance.toFixed(2));
            $("#lblTotalCashIn").text("Rs " + summary.totalCashIn.toFixed(2));
            $("#lblTotalCashOut").text("Rs " + summary.totalCashOut.toFixed(2));
            $("#lblTotalCreditPay").text("Rs " + summary.totalCreditPay.toFixed(2));
            $("#lblClosingBalance").text("Rs " + summary.closingBalance.toFixed(2));

            $("#tblDayBookBody").empty();

            if (list.length == 0) {

                $("#tblDayBookBody").append(`
                    <tr>
                        <td colspan="4" class="text-center">
                            No transactions found.
                        </td>
                    </tr>`);

                return;
            }

            list.forEach(function (item) {

                $("#tblDayBookBody").append(`

                    <tr>

                        <td>${item.particulars}</td>

                        <td class="text-end">
                            ${item.cashIn > 0 ? item.cashIn.toFixed(2) : "-"}
                        </td>

                        <td class="text-end">
                            ${item.cashOut > 0 ? item.cashOut.toFixed(2) : "-"}
                        </td>

                        <td class="text-end">
                            ${item.creditPay > 0 ? item.creditPay.toFixed(2) : "-"}
                        </td>

                    </tr>

                `);

            });

        },

        error: function () {

            toastr.error("Failed to load data");

        }

    });

}
