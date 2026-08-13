$(document).on('click', '.delete-outlet-btn', function () {

    const id = $(this).data('outlet-id');
    const fname = $(this).data('outlet-name');

    if (!confirm(`Are you sure you want to delete this record of ${fname} ?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'Outlet/Delete?OutletId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Table';
                }, 1000)

            } else {
                Toast.error(res.message);
            }
        },

        error: function () {
            toastr.error("Delete failed");
        }
    });
});