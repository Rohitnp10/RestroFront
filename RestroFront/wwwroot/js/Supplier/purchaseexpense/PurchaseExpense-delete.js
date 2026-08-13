$(document).on('click', '.deletepurchaseexpense', function () {

    const id = $(this).data('purchase-expense-id');
    const fname = $(this).data('purchase-expense-name');

    if (!confirm(`Are you sure you want to delete this record of ${fname} ?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'PurchaseExpense/Delete?PurchaseExpenseId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'PurchaseExpense';
                }, 1000)

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Delete failed");
        }
    });
});