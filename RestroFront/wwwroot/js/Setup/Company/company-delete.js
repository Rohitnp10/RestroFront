$(document).on('click', '.delete-btn', function () {

    const id = $(this).data('id');

    if (!confirm('Are you sure you want to delete this record?')) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'Company/Delete',

        data: { CompanyId: id },

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                // DataTables friendly refresh
                $('#CompanyTable').DataTable().ajax.reload(null, false);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Delete failed");
        }
    });
});