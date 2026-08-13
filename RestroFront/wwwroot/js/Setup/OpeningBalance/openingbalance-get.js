

function loadOpeningBalanceById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetOpeningBalanceById?OpeningBalanceId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            // =========================
            // Hidden ID
            // =========================
            $('#OpeningBalanceId').val(data.openingBalanceId);

            // =========================
            // TEXT / NUMBER FIELDS
            // =========================
            $('input[name="Amount"]').val(data.amount ?? 0);
            $('input[name="NepaliDate"]').val(data.nepaliDate ?? '');
            $('input[name="FiscalYear"]').val(data.fiscalYear ?? '');
            $('textarea[name="Description"]').val(data.description ?? '');

            // =========================
            // DATE FIELDS
            // =========================
            $('input[name="OpeningDate"]').val(formatDate(data.openingDate));

            // =========================
            // CHECKBOX
            // =========================
            $('input[name="IsActive"]').prop('checked', data.isActive);

            // =========================
            // OPEN MODAL
            // =========================
            $('#updateOpeningBalanceModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}