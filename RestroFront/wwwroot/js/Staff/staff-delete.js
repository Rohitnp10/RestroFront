$(document).on('click', '.delete-btn', function () {

    const id = $(this).data('staff-id');
    const fname = $(this).data('staff-fname');
    const lname = $(this).data('staff-lname');

    if (!confirm(`Are you sure you want to delete this record of ${fname} ${lname} ?`)) {
        return;
    }

    ajaxPostJson({
        url: getBaseUrl() + 'Staff/Delete?StaffId=' + id,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Staff';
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