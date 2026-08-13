$(function () {

    initUpdateBankInOutCascade();

});

function initUpdateBankInOutCascade() {

    // STEP 1

    $(document).on('change', '#UpdateBankInOutType', function () {

        const type = $(this).find(':selected').data('type');

        resetUpdateBankInOutCascade();

        if (!type)
            return;

        $('.UpdateBankWrapper').removeClass('d-none');

    });

    // STEP 2

    $(document).on('change', '#UpdateBankInOutBankId', function () {

        if (!$(this).val()) {

            $('.UpdateSourceWrapper').addClass('d-none');

            return;
        }

        $('.UpdateSourceWrapper').removeClass('d-none');

        const bankType =
            $('#UpdateBankInOutType option:selected').data('type');

        const supplier =
            $('#UpdateBankInOutSourceMode option[value="Supplier"]');

        const debtor =
            $('#UpdateBankInOutSourceMode option[value="Debtor"]');

        if (bankType === 'BankIn') {

            supplier.hide().prop('disabled', true);
            debtor.show().prop('disabled', false);

            if ($('#UpdateBankInOutSourceMode').val() === 'Supplier') {

                $('#UpdateBankInOutSourceMode').val('');

            }

        }
        else {

            supplier.show().prop('disabled', false);
            debtor.hide().prop('disabled', true);

        }

    });

    // STEP 3

    $(document).on('change', '#UpdateBankInOutSourceMode', function () {

        const mode = $(this).val();

        $('#UpdateBankInOutDebtorWrapper').addClass('d-none');
        $('#UpdateBankInOutSupplierWrapper').addClass('d-none');

        switch (mode) {

            case 'Debtor':
                $('#UpdateBankInOutDebtorWrapper').removeClass('d-none');
                break;

            case 'Supplier':
                $('#UpdateBankInOutSupplierWrapper').removeClass('d-none');
                break;
        }

    });

}

function resetUpdateBankInOutCascade() {

    $('.UpdateBankWrapper').addClass('d-none');
    $('.UpdateSourceWrapper').addClass('d-none');

    $('#UpdateBankInOutDebtorWrapper').addClass('d-none');
    $('#UpdateBankInOutSupplierWrapper').addClass('d-none');

    $('#UpdateBankInOutBankId').val('');
    $('#UpdateBankInOutSourceMode').val('');

    $('#UpdateBankInOutDebtorWrapper select').val('');
    $('#UpdateBankInOutSupplierWrapper select').val('');

    $('#UpdateBankInOutSourceMode option[value="Supplier"]')
        .show()
        .prop('disabled', false);

}

function loadBankInOutById(id) {

    $.ajax({

        url: getBaseUrl() + "GetBankInOutById",

        type: "GET",

        data: {
            BankInOutId: id
        },

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;

            }

            const d = res.data;

            resetUpdateBankInOutCascade();

            $('#UpdateBankInOutId').val(d.bankInOutId);

            $('#updateBankInOutModal input[name="Amount"]')
                .val(d.amount);

            $('#updateBankInOutModal input[name="Date"]')
                .val(d.date ? d.date.substring(0, 10) : '');

            $('#updateBankInOutModal textarea[name="Description"]')
                .val(d.description);

            // STEP 1
            $('#UpdateBankInOutType')
                .val(d.bankInOutType)
                .trigger('change');

            // STEP 2
            $('#UpdateBankInOutBankId')
                .val(d.bankId)
                .trigger('change');

            // STEP 3
            $('#UpdateBankInOutSourceMode')
                .val(d.sourceMode)
                .trigger('change');

            // Related dropdowns
            $('#UpdateBankInOutDebtorWrapper select')
                .val(d.debtorId);

            $('#UpdateBankInOutSupplierWrapper select')
                .val(d.supplierId);

            $('#updateBankInOutModal').modal('show');

        },

        error: function () {

            toastr.error("Unable to load Bank In Out.");

        }

    });

}


// Bind edit icon
$(document).on('click', '.editBankInOut', function () {
    var bankInOutId = $(this).data('bankinout-id');
    loadBankInOutById(bankInOutId);
});
