$(document).ready(function () {

    $('#btnAddonSave').on('click', function () {

        saveAddon();
    });

});

function saveAddon() {
    $('#btnAddonSave').prop('disabled', true);

    const btn = $('#btnAddonSave');

    if (!$('#AddonForm').valid()) {

        const validator = $('#AddonForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);

        return;
    }

    if (!$('#AddonForm').valid()) {
        return;
    }

    const form = document.getElementById('AddonForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'MenuAddon/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Menu';

                }, 1000);
            }
            else {

                toastr.error(response.message);
                $('#btnAddonSave').prop('disabled', false);

            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $('#btnAddonSave').prop('disabled', false);

        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}