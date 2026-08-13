$(document).ready(function () {

    $('#btnStaffSave').on('click', function () {

        saveStaff();
    });

});

function saveStaff() {

    const btn = $('#btnStaffSave');
    $('#btnStaffSave').prop('disabled', true);


    if (!$('#CreateStaffForm').valid()) {

        const validator = $('#CreateStaffForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnStaffSave').prop('disabled', false);

        return;
    }

    const designation = $('#Designation').val();

    if (!designation || designation.trim() === '-- Select Role --') {
        Toast.error('Designation is required.');
        $('#DesignationId').focus();
        $('#btnStaffSave').prop('disabled', false);

        return;
    }

    if (!$('#CreateStaffForm').valid()) {

        console.log($('#CreateStaffForm').validate().errorList);
        $('#btnStaffSave').prop('disabled', false);

        return; 
    }

    const form = document.getElementById('CreateStaffForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Staff/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Staff';

                }, 1000);
                $('#btnStaffSave').prop('disabled', false);

            }
            else {
                $('#btnStaffSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnStaffSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnStaffSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}