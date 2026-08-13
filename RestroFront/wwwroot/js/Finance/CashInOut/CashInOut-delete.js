$(document).on('click', '.deletecashinout', function () {

    const id = $(this).data('cashinout-id');
    const fname = $(this).data('cashinout-name');

    if (!confirm(`Are you sure you want to delete this record of ${fname} ?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'CashInOut/Delete?CashInOutId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'CashInOut';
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