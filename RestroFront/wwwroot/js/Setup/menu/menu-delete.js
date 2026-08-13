$(document).on('click', '.delete-menu', function () {

    const id = $(this).data('menu-id');
    const name = $(this).data('menu-name');

    if (!confirm(`Are you sure you want to delete ${name} record?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'Menu/Delete?MenuId='+ id,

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