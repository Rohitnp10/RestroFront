$(document).on('click', '.deletebank', function () {

    const id = $(this).data('bank-id');
    const fname = $(this).data('bank-name');

    if (!confirm(`Are you sure you want to delete this record of ${fname} ?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'Bank/Delete?BankId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Bank';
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