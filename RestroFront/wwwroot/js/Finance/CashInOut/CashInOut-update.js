$(document).ready(function () {

    $('#btnCashInOutUpdate').on('click', function () {

        updateCashInOut();
    });

});
function updateCashInOut() {

    const form = $('#UpdateCashInOutForm');
    const btn = $('#btnCashInOutUpdate');
    $('#btnCashInOutUpdate').prop('disabled', true);

    if (!$('#UpdateCashInOutForm').valid()) {

        const validator = $('#UpdateCashInOutForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnCashInOutUpdate').prop('disabled', false);


        return;
    }

    if (!form.valid()) {
        console.log(form.validate().errorList);
        $('#btnCashInOutUpdate').prop('disabled', false);

        return;
    }

    btn.prop('disabled', true);
    setButtonLoading(btn, true);

    const payload = {
        CashInOutId: parseInt($('#UpdateCashInOutId').val()) || 0,
        CashInOutType: parseInt($('#UpdateCashInOutType').val()) || 0,
        PaymentTransactionType: parseInt($('#UpdateCashInOutPaymentTransactionType').val()) || 0,
        SourceMode: $('#UpdateCashInOutSourceMode').val(),
        BankId: parseInt($('#UpdateCashInOutBankId').val()) || null,
        DebtorId: parseInt($('#UpdateCashInOutDebtorWrapper select').val()) || null,
        SupplierId: parseInt($('#UpdateCashInOutSupplierWrapper select').val()) || null,
        Amount: parseFloat($('#updateCashInOutModal input[name="Amount"]').val()) || 0,
        Date: $('#updateCashInOutModal input[name="Date"]').val(),
        Description: $('#updateCashInOutModal textarea[name="Description"]').val(),
        userId: userData.userId,
        branchId: userData.branchId,
        mode: userData.mode
    };

    console.log(payload);

    $.ajax({

        url: getBaseUrl() + 'CashInOut/Edit',

        type: 'POST',

        contentType: 'application/json; charset=utf-8',

        dataType: 'json',

        data: JSON.stringify(payload),

        headers: {
            RequestVerificationToken: form.find('input[name="__RequestVerificationToken"]').val()
        },

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(function () {
                    window.location.href = getBaseUrl() + 'CashInOut';
                }, 1000);

            } else {
                $('#btnCashInOutUpdate').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {

            console.log(xhr.responseText);
            $('#btnCashInOutUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {

            btn.prop('disabled', false);
            $('#btnCashInOutUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }

    });

}