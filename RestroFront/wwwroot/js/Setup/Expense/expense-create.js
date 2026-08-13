$(document).ready(function () {

    $('#btnExpenseSave').on('click', function () {

        saveExpense();
    });

});

function saveExpense() {
    $('#btnExpenseSave').prop('disabled', true);

    const btn = $('#btnExpenseSave');

    if (!$('#CreateExpenseForm').valid()) {

        console.log($('#CreateExpenseForm').validate().errorList);

        return;
    }

    const form = document.getElementById('CreateExpenseForm');

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    const formData = new FormData(form);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Expense/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Expense';

                }, 1000);
            }
            else {

                toastr.error(response.message);
                $('#btnExpenseSave').prop('disabled', false);

            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $('#btnExpenseSave').prop('disabled', false);

        },

        complete: function () {

            setButtonLoading(btn, false);
        }
    });
}
