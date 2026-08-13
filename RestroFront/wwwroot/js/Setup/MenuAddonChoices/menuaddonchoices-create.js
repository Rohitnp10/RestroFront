$(document).ready(function () {

    $('#btnSave').on('click', function () {

        saveTable();
    });

});

function saveTable() {

    const btn = $('#btnSave');

    if (!$('#TableForm').valid()) {
        return;
    }

    const form = document.getElementById('TableForm');

    const formData = new FormData(form);


    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Table/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Table';

                }, 1000);
            }
            else {

                toastr.error(response.message);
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