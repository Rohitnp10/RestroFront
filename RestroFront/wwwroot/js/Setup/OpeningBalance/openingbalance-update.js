// Bind Opening Balance Details
$(document).on('click', '.editOpeningBalance', function () {
    var openingBalanceId = $(this).data('opening-balance-id');
    loadOpeningBalanceById(openingBalanceId);
});

$(document).ready(function () {

    $('#btnOpeningBalanceUpdate').click(function () {

        updateOpeningBalance();
    });

});

function updateOpeningBalance() {

    const btn = $('#btnOpeningBalanceUpdate');
    $('#btnOpeningBalanceUpdate').prop('disabled', true);

    if (!$('#UpdateOpeningBalanceForm').valid()) {

        const validator = $('#UpdateOpeningBalanceForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnOpeningBalanceUpdate').prop('disabled', false);

        return;
    }

    const form = document.getElementById('UpdateOpeningBalanceForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'OpeningBalance/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'OpeningBalance';
                }, 1000);
                $('#btnOpeningBalanceUpdate').prop('disabled', false);


            } else {
                $('#btnOpeningBalanceUpdate').prop('disabled', false);

                Toast.error(res.message);
            }
        },

        error: function (xhr) {
            $('#btnOpeningBalanceUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnOpeningBalanceUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
