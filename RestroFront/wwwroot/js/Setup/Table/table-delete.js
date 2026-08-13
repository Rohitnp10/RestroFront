$(document).on('click', '.delete-btn', function () {

    const id = $(this).data('table-id');
    const name = $(this).data('table-name');


    if (!confirm(`Are you sure you want to delete this record of ${name} ?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'Table/Delete?TableId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Table';
                },1000)

            } else {
                Toast.error(res.message);
            }
        },

        error: function () {
            toastr.error("Delete failed");
        }
    });
});