// Bind Expense Details
$(document).on('click', '.editExpense', function () {
    var expenseId = $(this).data('expense-id');
    loadExpenseById(expenseId);
});


$(document).ready(function () {

    $('#btnExpenseUpdate').click(function () {

        updateExpense();
    });

});

function updateExpense() {
    $('#btnExpenseUpdate').prop('disabled', true);

    const btn = $('#btnExpenseUpdate');

    const form = document.getElementById('UpdateExpenseForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Expense/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Expense';
                }, 1000);

            } else {
                toastr.error(res.message);
                $('#btnExpenseUpdate').prop('disabled', false);

            }
        },

        error: function (xhr) {
            handleAjaxError(xhr);
            $('#btnExpenseUpdate').prop('disabled', false);

        },

        complete: function () {
            setButtonLoading(btn, false);
        }
    });
}
