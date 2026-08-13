$(document).on('click', '.delete-topping', function () {

    const id = $(this).data('topping-id');
    const name = $(this).data('topping-name');

    if (!confirm(`Are you sure you want to delete ${name} record?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'MenuTopping/Delete?MenuToppingId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Menu';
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