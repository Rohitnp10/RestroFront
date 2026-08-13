


$(document).ready(function () {

    $('#btnStaffUpdate').click(function () {

        updateTable();
    });

});

function updateTable() {
    $('#btnStaffUpdate').prop('disabled', true);

    const btn = $('#btnStaffUpdate');

    if (!$('#UpdateStaffForm').valid()) {

        const validator = $('#UpdateStaffForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnStaffUpdate').prop('disabled', false);

        return;
    }



    const form = document.getElementById('UpdateStaffForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Staff/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Staff';
                }, 1000);
                $('#btnStaffUpdate').prop('disabled', false);


            } else {
                Toast.error(res.message);
                $('#btnStaffUpdate').prop('disabled', false);

            }
        },

        error: function (xhr) {
            $('#btnStaffUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnStaffUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}