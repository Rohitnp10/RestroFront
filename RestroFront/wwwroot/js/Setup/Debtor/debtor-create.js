$(document).ready(function () {

    $('#btnDebtorSave').on('click', function () {

        saveDebtor();
    });

});

function saveDebtor() {
    $('#btnDebtorSave').prop('disabled', true);

    const btn = $('#btnDebtorSave');

    if (!$('#CreateDebtorForm').valid()) {

        const validator = $('#CreateDebtorForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);

        return;
    }

    if (!$('#CreateDebtorForm').valid()) {

        console.log($('#CreateDebtorForm').validate().errorList);

        return; 
    }

    const form = document.getElementById('CreateDebtorForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Debtor/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Debtor';

                }, 1000);
            }
            else {

                toastr.error(response.message);
                $('#btnDebtorSave').prop('disabled', false);

            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $('#btnDebtorSave').prop('disabled', false);

        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}