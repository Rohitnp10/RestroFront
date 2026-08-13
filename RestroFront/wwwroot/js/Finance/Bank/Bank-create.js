$(document).ready(function () {

    $('#btnBankSave').on('click', function () {

        saveBank();
    });

});

function saveBank() {

    const btn = $('#btnBankSave');
    $('#btnBankSave').prop('disabled', true);


    if (!$('#CreateBankForm').valid()) {

        const validator = $('#CreateBankForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnBankSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('CreateBankForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Bank/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Bank';

                }, 1000);
                $('#btnBankSave').prop('disabled', false);

            }
            else {

                toastr.error(response.message);
                $('#btnBankSave').prop('disabled', false);

            }
        },

        error: function (xhr) {
            $('#btnBankSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnBankSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
