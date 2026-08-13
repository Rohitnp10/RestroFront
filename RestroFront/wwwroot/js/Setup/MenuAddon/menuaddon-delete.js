$(document).on('click', '.delete-addon', function () {

    const id = $(this).data('addon-id');
    const name = $(this).data('addon-name');

    if (!confirm(`Are you sure you want to delete ${name} record?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'MenuAddon/Delete?MenuAddonId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Menu';
                },1000)

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Delete failed");
        }
    });
});