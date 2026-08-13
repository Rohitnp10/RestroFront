$(function () {

    $('#btnBankInOutSave')
        .off('click')
        .on('click', function (e) {
            e.preventDefault();
            saveBankInOut();
        });

});

let isBankInOutSaving = false;

function saveBankInOut() {

    if (isBankInOutSaving)
        return;

    const btn = $('#btnBankInOutSave');
    $('#btnBankInOutSave').prop('disabled', true);

    if (!$('#CreateBankInOutForm').valid()) {

        const validator = $('#CreateBankInOutForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);

        $('#btnBankInOutSave').prop('disabled', false);


        return;
    }


    if (!$('#CreateBankInOutForm').valid()) {
        console.log($('#CreateBankInOutForm').validate().errorList);
        $('#btnBankInOutSave').prop('disabled', false);

        return;
    }

    isBankInOutSaving = true;
    btn.prop('disabled', true);

    const payload = {
        BankInOutType: parseInt($('#BankInOutType').val()) || null,
        BankId: parseInt($('#BankInOutBankId').val()) || null,
        SourceMode: $('#BankInOutSourceMode').val(),
        DebtorId: parseInt($('#BankInOutDebtorWrapper select').val()) || null,
        SupplierId: parseInt($('#BankInOutSupplierWrapper select').val()) || null,
        Amount: parseFloat($('input[name="Amount"]').val()) || 0,
        Date: $('input[name="Date"]').val(),
        Description: $('textarea[name="Description"]').val(),
        userId:  userData.userId,
        branchId: userData.branchId,
        mode: userData.mode
    };

    $.ajax({
        url: getBaseUrl() + 'BankInOut/Create',
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        data: JSON.stringify(payload),
        headers: {
            RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
        },

        beforeSend: function () {
            setButtonLoading(btn, true);
        },

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(function () {
                    window.location.href = getBaseUrl() + 'BankInOut';
                }, 1000);

            } else {
                $('#btnBankInOutSave').prop('disabled', false);
                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnBankInOutSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            isBankInOutSaving = false;
            btn.prop('disabled', false);
            setButtonLoading(btn, false);
        }
    });
}