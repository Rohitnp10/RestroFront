$(document).ready(function () {

    $('#btnUpdate').click(function () {

        updateMenu();
    });

});

function updateMenu() {

    const btn = $('#btnUpdate');

    const form = document.getElementById('menuForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Menu/Edit',

        data: formData,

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

        error: function (xhr) {
            handleAjaxError(xhr);
        },

        complete: function () {
            setButtonLoading(btn, false);
        }
    });
}