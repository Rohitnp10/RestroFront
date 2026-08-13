$(document).ready(function () {

    $('#btnPurchaseExpenseUpdate').click(function () {

        updatePurchaseExpense();
    });

});

function updatePurchaseExpense() {
    $('#btnPurchaseExpenseUpdate').prop('disabled', true);

    const btn = $('#btnPurchaseExpenseUpdate');


    if (!$('#UpdatePurchaseExpenseForm').valid()) {

        const validator = $('#UpdatePurchaseExpenseForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnPurchaseExpenseUpdate').prop('disabled', false);

        return;
    }

    const form = document.getElementById('UpdatePurchaseExpenseForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'PurchaseExpense/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'PurchaseExpense';
                }, 1000);

                $('#btnPurchaseExpenseUpdate').prop('disabled', false);


            } else {
                Toast.error(res.message);
                $('#btnPurchaseExpenseUpdate').prop('disabled', false);

            }
        },

        error: function (xhr) {
            $('#btnPurchaseExpenseUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnPurchaseExpenseUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
