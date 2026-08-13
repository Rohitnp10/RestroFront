
$(document).on('click', '[data-bs-target="#addStaffModal"]', function () {

    loadRoles();

});


function loadRoles() {

    ajaxGet({
        url: getBaseUrl() + 'getRoles',

        success: function (res) {

            if (res.success) {

                const data = res.data;
                const select = $('select[name="Designation"]');

                select.empty();

                data.forEach(function (item) {
                    select.append(new Option(item.text, item.text, false, item.selected));
                });




            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}



$(document).on('click', '[data-bs-target="#updateStaffModal"]', function () {

    let staffId = $(this).data('staff-id');

    loadStaffById(staffId);

});


function loadStaffById(id) {

    ajaxGet({
        url: getBaseUrl() + 'getStaffById?StaffId=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                // Load roles first and select designation
                loadUpdateRoles(data.designation);

                // Hidden ID
                $('#upd_StaffId').val(data.staffId);
                $('#upd_IdentityUserId').val(data.identityUserId);

                // Basic Info
                $('#upd_StaffCode').val(data.staffCode ?? '');
                $('#upd_FirstName').val(data.firstName ?? '');
                $('#upd_MiddleName').val(data.middleName ?? '');
                $('#upd_LastName').val(data.lastName ?? '');
                $('#upd_ContactNumber').val(data.contactNumber ?? '');
                $('#upd_AlternateContactNumber').val(data.alternateContactNumber ?? '');
                $('#upd_EmailAddress').val(data.emailAddress ?? '');
                $('#upd_Address').val(data.address ?? '');

                // Dates
                $('#upd_DateOfBirth').val(
                    data.dateOfBirth
                        ? new Date(data.dateOfBirth).toISOString().split('T')[0]
                        : ''
                );

                $('#upd_JoiningDate').val(
                    data.joiningDate
                        ? new Date(data.joiningDate).toISOString().split('T')[0]
                        : ''
                );

                // Salary
                $('#upd_Salary').val(data.salary ?? 0);

                // Emergency Contact
                $('#upd_EmergencyContactName').val(data.emergencyContactName ?? '');
                $('#upd_EmergencyContactNumber').val(data.emergencyContactNumber ?? '');

                // Is Active
                $('#upd_IsActive').prop('checked', data.isActive === true);

                // Open Modal
                $('#updateStaffModal').modal('show');

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}


function loadUpdateRoles(selectedDesignation) {

    ajaxGet({
        url: getBaseUrl() + 'getRoles',

        success: function (res) {

            if (res.success) {

                const select = $('#upd_Designation');

                select.empty();

                res.data.forEach(function (item) {

                    select.append(
                        new Option(
                            item.text,
                            item.text,
                            false,
                            item.text === selectedDesignation
                        )
                    );

                });

                // If using Select2
                if (select.hasClass('select2-hidden-accessible')) {
                    select.val(selectedDesignation).trigger('change');
                } else {
                    select.val(selectedDesignation);
                }

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load roles");
        }
    });
}