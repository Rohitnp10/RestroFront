$(document).on('click', '.delete-menu-variation-btn', function () {

    const id = $(this).data('menu-variation-id');
    const name = $(this).data('menu-variation-name');

    if (!confirm(`Are you sure you want to delete ${name} record?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'MenuVariation/Delete?MenuVariationId='+ id,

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