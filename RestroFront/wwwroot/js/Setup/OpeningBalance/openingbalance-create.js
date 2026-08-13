$(document).ready(function () {

    $('#btnOpeningBalanceSave').on('click', function () {

        saveOpeningBalance();
    });

});

function saveOpeningBalance() {

    const btn = $('#btnOpeningBalanceSave');
    $('#btnOpeningBalanceSave').prop('disabled', true);

    if (!$('#CreateOpeningBalanceForm').valid()) {

        const validator = $('#CreateOpeningBalanceForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnOpeningBalanceSave').prop('disabled', false);

        return;
    }

    if (!$('#CreateOpeningBalanceForm').valid()) {

        console.log($('#CreateOpeningBalanceForm').validate().errorList);

        return;
    }

    const form = document.getElementById('CreateOpeningBalanceForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'OpeningBalance/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'OpeningBalance';

                }, 1000);
                $('#btnOpeningBalanceSave').prop('disabled', false);

            }
            else {
                $('#btnOpeningBalanceSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnOpeningBalanceSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnOpeningBalanceSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
