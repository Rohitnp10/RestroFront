/**
 * report-export.js
 * One reusable module for every report page's "Excel" / "Pdf" buttons.
 * It reads whatever filters are currently in the page's <form> (serialized as-is,
 * whatever fields that report happens to have) and forwards them as the querystring
 * to the matching Print-Pdf / Export-Excel controller action - so filters and export
 * output can never drift apart.
 *
 * Usage (bottom of each report view, after jQuery is loaded):
 *   <script src="~/js/report-export.js"></script>
 *   <script>
 *       $(function () {
 *           ReportExport.init({ reportKey: 'DailySales', route: '/Daily-Sales-Report' });
 *       });
 *   </script>
 *
 * Requires the page to have:
 *   - A <form> containing the filter inputs (method="get", the same one used for Search)
 *   - #{reportKey}Pdf   element (e.g. #DailySalesPdf)
 *   - #{reportKey}Excel element (e.g. #DailySalesExcel)
 */
(function (window, $) {
    'use strict';

    function buildQueryString(formSelector) {
        var $form = $(formSelector).first();
        return $form.length ? $form.serialize() : '';
    }

    function openPdf(route, formSelector) {
        var qs = buildQueryString(formSelector);
        var url = route + '/Print-Pdf' + (qs ? ('?' + qs) : '');
        window.open(url, '_blank');
    }

    function downloadExcel(route, formSelector) {
        var qs = buildQueryString(formSelector);
        var url = route + '/Export-Excel' + (qs ? ('?' + qs) : '');
        // Content-Disposition: attachment on the response triggers a download
        // without navigating the user away from the report page.
        window.location.href = url;
    }

    var ReportExport = {
        /**
         * @param {Object} config
         * @param {string} config.reportKey    Prefix used in the button element ids, e.g. 'DailySales'
         * @param {string} config.route        Controller route base, e.g. '/Daily-Sales-Report'
         * @param {string} [config.formSelector] Defaults to 'form'
         */
        init: function (config) {
            var formSelector = config.formSelector || 'form';
            var $pdfBtn = $('#' + config.reportKey + 'Pdf');
            var $excelBtn = $('#' + config.reportKey + 'Excel');

            $pdfBtn.off('click.reportExport').on('click.reportExport', function (e) {
                e.preventDefault();
                openPdf(config.route, formSelector);
            });

            $excelBtn.off('click.reportExport').on('click.reportExport', function (e) {
                e.preventDefault();
                downloadExcel(config.route, formSelector);
            });
        }
    };

    window.ReportExport = ReportExport;
})(window, jQuery);
