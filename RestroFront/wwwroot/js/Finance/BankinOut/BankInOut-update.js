$(document).ready(function () {

    $('#btnBankInOutUpdate').on('click', function () {

        updateBankInOut();
    });

});

function updateBankInOut() {

    const form = $('#UpdateBankInOutForm');
    const btn = $('#btnBankInOutUpdate');

    $('#UpdateBankInOutForm').prop('disabled', true);


    if (!$('#UpdateBankInOutForm').valid()) {

        const validator = $('#UpdateBankInOutForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#UpdateBankInOutForm').prop('disabled', false);

        return;
    }

    if (!form.valid())
        return;

    const payload = {
        BankInOutId: parseInt($('#UpdateBankInOutId').val()) || 0,
        BankInOutType: parseInt($('#UpdateBankInOutType').val()) || 0,
        BankId: parseInt($('#UpdateBankInOutBankId').val()) || null,
        SourceMode: $('#UpdateBankInOutSourceMode').val(),
        DebtorId: parseInt($('#UpdateBankInOutDebtorWrapper select').val()) || null,
        SupplierId: parseInt($('#UpdateBankInOutSupplierWrapper select').val()) || null,
        Amount: parseFloat($('#updateBankInOutModal input[name="Amount"]').val()) || 0,
        Date: $('#updateBankInOutModal input[name="Date"]').val(),
        Description: $('#updateBankInOutModal textarea[name="Description"]').val(),
        userId: userData.userId,
        branchId: userData.branchId,
        mode: userData.mode
    };

    console.log(JSON.stringify(payload));

    $.ajax({

        url: getBaseUrl() + "BankInOut/Edit",

        type: "POST",

        contentType: "application/json; charset=utf-8",

        dataType: "json",

        data: JSON.stringify(payload),

        headers: {
            RequestVerificationToken:
                form.find('input[name="__RequestVerificationToken"]').val()
        },

        success: function (res) {
            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'BankInOut';
                }, 1000);
                $('#UpdateBankInOutForm').prop('disabled', false);


            } else {
                $('#UpdateBankInOutForm').prop('disabled', false);

                Toast.error(res.message);
            }

        },

        error: function (xhr) {
            $('#UpdateBankInOutForm').prop('disabled', false);

            console.log(xhr.responseText);

        }

    });

}