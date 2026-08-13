$(document).ready(function () {

    $('#btnUpdate').click(function () {

        updateTable();
    });

});

function updateTable() {

    const btn = $('#btnUpdate');

    const form = document.getElementById('TableForm');

    const formData = new FormData(form);


    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Table/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Table';
                }, 1000);

            } else {
                toastr.error(res.message);
            }
        },

        error: function (xhr) {
            handleAjaxError(xhr);
        },

        complete: function () {
            setButtonLoading(btn, false);
        }
    });
}