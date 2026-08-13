$(document).on('click', '.delete-btn', function () {

    const id = $(this).data('epay-id');
    const fname = $(this).data('epay-name');

    if (!confirm(`Are you sure you want to delete this record of ${fname} ?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'Epay/Delete?EpayId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'epay';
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