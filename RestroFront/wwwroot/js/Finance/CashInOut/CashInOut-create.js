$(function () {
    $('#btnCashInOutSave')
        .off('click')
        .on('click', function (e) {
            e.preventDefault();
            saveCashInOut();
        });
});

function saveCashInOut() {

    const btn = $('#btnCashInOutSave');
    $('#btnCashInOutSave').prop('disabled', true);

    if (!$('#CreateCashInOutForm').valid()) {

        const validator = $('#CreateCashInOutForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnCashInOutSave').prop('disabled', false);

        return;
    }


    btn.prop('disabled', true);
    if (!$('#CreateCashInOutForm').valid()) {
        return;
    }

    const payload = {
        CashInOutId: parseInt($('#CashInOutId').val()) || 0,
        CashInOutType: parseInt($('#CashInOutType').val()) || null,
        PaymentTransactionType: parseInt($('#CashInOutPaymentTransactionType').val()) || null,
        SourceMode: $('#CashInOutSourceMode').val(),
        BankId: parseInt($('select[name="BankId"]').val()) || null,
        DebtorId: parseInt($('#CashInOutDebtorWrapper select').val()) || null,
        SupplierId: parseInt($('#CashInOutSupplierWrapper select').val()) || null,
        Amount: parseFloat($('input[name="Amount"]').val()) || 0,
        Date: $('input[name="Date"]').val(),
        Description: $('textarea[name="Description"]').val(),
        userId: userData.userId,
        branchId: userData.branchId,
        mode: userData.mode
    };

    const token = $('input[name="__RequestVerificationToken"]').val();

    setButtonLoading(btn, true);

    $.ajax({
        url: getBaseUrl() + 'CashInOut/Create',
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify(payload),
        headers: {
            RequestVerificationToken: token
        },
        success: function (response) {

            if (response.success) {
                Toast.success(response.message);

                setTimeout(function () {
                    window.location.href = getBaseUrl() + 'CashInOut';
                }, 1000);
            } else {
                btn.prop('disabled', false);
                $('#btnCashInOutSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },
        error: function (xhr) {
            $('#btnCashInOutSave').prop('disabled', false);

            handleAjaxError(xhr);
        },
        complete: function () {
            btn.prop('disabled', false);
            $('#btnCashInOutSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
