$(function () {

    initBankInOutCascade();

});

function initBankInOutCascade() {

    // STEP 1 - Bank In / Bank Out
    $(document).on('change', '#BankInOutType', function () {

        const type = $(this).find(':selected').data('type');

        resetBankInOutCascade();

        if (!type)
            return;

        $('.BankInOutBankWrapper').removeClass('d-none');

    });

    // STEP 2 - Bank Selected
    $(document).on('change', '#BankInOutBankId', function () {

        const bankId = $(this).val();

        $('.BankInOutSourceWrapper').addClass('d-none');

        $('#BankInOutSourceMode').val('');

        $('#BankInOutDebtorWrapper').addClass('d-none');
        $('#BankInOutSupplierWrapper').addClass('d-none');

        if (!bankId)
            return;

        $('.BankInOutSourceWrapper').removeClass('d-none');

        const bankType = $('#BankInOutType option:selected').data('type');

        const supplierOption =
            $('#BankInOutSourceMode option[value="Supplier"]');

        const debtorOption =
            $('#BankInOutSourceMode option[value="Debtor"]');

        if (bankType === "BankIn") {

            // Bank In -> Supplier not allowed
            supplierOption.hide().prop('disabled', true);
            debtorOption.show().prop('disabled', false);

        } else {

            // Bank Out -> Supplier allowed
            supplierOption.show().prop('disabled', false);
            debtorOption.hide().prop('disabled', true);

        }

    });

    // STEP 3 - Source Mode
    $(document).on('change', '#BankInOutSourceMode', function () {

        const mode = $(this).val();

        $('#BankInOutDebtorWrapper').addClass('d-none');
        $('#BankInOutSupplierWrapper').addClass('d-none');

        $('#BankInOutDebtorWrapper select').val('');
        $('#BankInOutSupplierWrapper select').val('');

        switch (mode) {

            case 'Debtor':
                $('#BankInOutDebtorWrapper').removeClass('d-none');
                break;

            case 'Supplier':
                $('#BankInOutSupplierWrapper').removeClass('d-none');
                break;
        }

    });

}

function resetBankInOutCascade() {

    $('.BankInOutBankWrapper').addClass('d-none');
    $('.BankInOutSourceWrapper').addClass('d-none');

    $('#BankInOutDebtorWrapper').addClass('d-none');
    $('#BankInOutSupplierWrapper').addClass('d-none');

    $('#BankInOutBankId').val('');
    $('#BankInOutSourceMode').val('');

    $('#BankInOutDebtorWrapper select').val('');
    $('#BankInOutSupplierWrapper select').val('');

    $('#BankInOutSourceMode option[value="Supplier"]')
        .show()
        .prop('disabled', false);

}
