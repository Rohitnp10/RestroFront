$(document).on('click', '.action-menu-header-delete', function () {

    const id = $(this).data('menu-header-id');
    const name = $(this).data('menu-header-name');

    if (!confirm('Are you sure you want to delete this record?')) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'MenuHeader/Delete?MenuHeaderId=' + id,


        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Menu';
                }, 1000);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Delete failed");
        }
    });
});