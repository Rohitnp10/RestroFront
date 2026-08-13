function loadPurchaseExpenseById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetPurchaseExpenseById?PurchaseExpenseId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            // =========================
            // Hidden ID
            // =========================
            $('#PurchaseExpenseId').val(data.purchaseExpenseId);

            // =========================
            // TEXT / SELECT / DATE FIELDS
            // =========================
            $('input[name="ExpenseNumber"]').val(data.expenseNumber ?? '');
            $('input[name="ExpenseDate"]').val(data.expenseDate ? data.expenseDate.split('T')[0] : '');
            $('select[name="SupplierId"]').val(data.supplierId ?? '');
            $('input[name="Amount"]').val(data.amount ?? 0);
            $('select[name="PaymentMethod"]').val(data.paymentMethod ?? '');
            $('input[name="ReferenceNumber"]').val(data.referenceNumber ?? '');
            $('textarea[name="Description"]').val(data.description ?? '');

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
            // CHECKBOX
            // =========================
            $('input[name="IsPaid"]').prop('checked', data.isPaid);

            // =========================
            // OPEN MODAL
            // =========================
            $('#updatePurchaseExpenseModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

// Bind Purchase Expense Details
$(document).on('click', '.editPurchaseExpense', function () {
    var PurchaseExpenseId = $(this).data('purchase-expense-id');
    loadPurchaseExpenseById(PurchaseExpenseId);
});
