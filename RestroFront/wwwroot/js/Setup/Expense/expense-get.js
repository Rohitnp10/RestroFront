function loadExpenseById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetExpenseById?ExpenseId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            // =========================
            // Hidden ID
            // =========================
            $('#ExpenseId').val(data.expenseId);

            // =========================
            // TEXT / NUMBER FIELDS
            // =========================
            $('input[name="Title"]').val(data.title ?? '');
            $('input[name="Amount"]').val(data.amount ?? 0);
            $('input[name="ExpenseCategory"]').val(data.expenseCategory ?? '');
            $('input[name="ReferenceNumber"]').val(data.referenceNumber ?? '');
            $('input[name="ExpenseNumber"]').val(data.expenseNumber ?? '');
            $('input[name="NepaliDate"]').val(data.nepaliDate ?? '');
            $('input[name="FiscalYear"]').val(data.fiscalYear ?? '');
            $('textarea[name="Description"]').val(data.description ?? '');

            // =========================
            // DATE FIELDS
            // =========================
            $('input[name="ExpenseDate"]').val(formatDate(data.expenseDate));

            // =========================
            // DROPDOWNS
            // =========================
            $('select[name="SupplierId"]').val(data.supplierId ?? '');
            $('select[name="PaymentMethod"]').val(data.paymentMethod ?? '');

            // =========================
            // ATTACHMENT (existing file link)
            // =========================
            if (data.attachmentPath) {
                $('#existingExpenseAttachmentLink').html(
                    `<a href="${data.attachmentPath}" target="_blank">View current attachment</a>`
                );
            } else {
                $('#existingExpenseAttachmentLink').html('');
            }

            // =========================
            // CHECKBOXES
            // =========================
            $('input[name="IsPaid"]').prop('checked', data.isPaid);
            $('input[name="IsActive"]').prop('checked', data.isActive);

            // =========================
            // OPEN MODAL
            // =========================
            $('#updateExpenseModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}
