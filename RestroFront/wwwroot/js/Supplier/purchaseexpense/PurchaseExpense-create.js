$(document).ready(function () {

    $('#btnPurchaseExpenseSave').on('click', function () {

        savePurchaseExpense();
    });

});

function savePurchaseExpense() {

    const btn = $('#btnPurchaseExpenseSave');
    $('#btnPurchaseExpenseSave').prop('disabled', true);

    if (!$('#CreatePurchaseExpenseForm').valid()) {

        const validator = $('#CreatePurchaseExpenseForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnPurchaseExpenseSave').prop('disabled', false);

        return;
    }


    if (!$('#CreatePurchaseExpenseForm').valid()) {

        console.log($('#CreatePurchaseExpenseForm').validate().errorList);
        $('#btnPurchaseExpenseSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('CreatePurchaseExpenseForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'PurchaseExpense/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'PurchaseExpense';

                }, 1000);
                $('#btnPurchaseExpenseSave').prop('disabled', false);

            }
            else {
                $('#btnPurchaseExpenseSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnPurchaseExpenseSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnPurchaseExpenseSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
