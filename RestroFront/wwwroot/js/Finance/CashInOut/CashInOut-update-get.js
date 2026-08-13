$(function () {

    initUpdateCashInOutCascade();

    $(document).on('click', '.editCashInOut', function () {

        const id = $(this).data('cashinout-id');

        loadCashInOutById(id);

    });

});


// ===============================================================
// UPDATE CASCADE
// ===============================================================

function initUpdateCashInOutCascade() {

    // Step 1

    $(document).on('change', '#UpdateCashInOutType', function () {

        const hasValue = !!$(this).val();

        $('.UpdatePaymentReceived')
            .toggleClass('d-none', !hasValue);

        if (!hasValue) {

            resetUpdateCashInOutPaymentTransactionType();

        }

    });


    // Step 2

    $(document).on('change', '#UpdateCashInOutPaymentTransactionType', function () {

        const type = $(this)
            .find(':selected')
            .data('type');

        resetUpdateCashInOutSourceMode();

        if (!type) {

            $('.UpdateSourceMode').addClass('d-none');
            return;

        }

        $('.UpdateSourceMode').removeClass('d-none');

        const source = $('#UpdateCashInOutSourceMode');

        const supplier =
            source.find('option[value="Supplier"]');

        const bank =
            source.find('option[value="Bank"]');

        const debtor =
            source.find('option[value="Debtor"]');

        if (type === "Received") {

            supplier.prop('disabled', true).hide();
            bank.prop('disabled', true).hide();
            debtor.prop('disabled', false).show();

        }
        else {

            supplier.prop('disabled', false).show();
            bank.prop('disabled', false).show();
            debtor.prop('disabled', true).hide();
        }

        source.val('');

    });


    // Step 3

    $(document).on('change', '#UpdateCashInOutSourceMode', function () {

        const mode = $(this).val();

        $('.UpdateBankLists').addClass('d-none');

        $('#UpdateCashInOutDebtorWrapper')
            .addClass('d-none');

        $('#UpdateCashInOutSupplierWrapper')
            .addClass('d-none');

        resetUpdateCashInOutCounterpartySelects();

        switch (mode) {

            case "Bank":

                $('.UpdateBankLists')
                    .removeClass('d-none');

                break;

            case "Debtor":

                $('#UpdateCashInOutDebtorWrapper')
                    .removeClass('d-none');

                break;

            case "Supplier":

                $('#UpdateCashInOutSupplierWrapper')
                    .removeClass('d-none');

                break;
        }

    });

}


// ===============================================================
// RESETS
// ===============================================================

function resetUpdateCashInOutPaymentTransactionType() {

    $('#UpdateCashInOutPaymentTransactionType').val('');

    $('.UpdateSourceMode').addClass('d-none');

    resetUpdateCashInOutSourceMode();

}

function resetUpdateCashInOutSourceMode() {

    $('#UpdateCashInOutSourceMode').val('');

    $('.UpdateBankLists').addClass('d-none');

    $('#UpdateCashInOutDebtorWrapper')
        .addClass('d-none');

    $('#UpdateCashInOutSupplierWrapper')
        .addClass('d-none');

    resetUpdateCashInOutCounterpartySelects();

}

function resetUpdateCashInOutCounterpartySelects() {

    $('#UpdateCashInOutBankId').val('');

    $('#UpdateCashInOutDebtorWrapper select').val('');

    $('#UpdateCashInOutSupplierWrapper select').val('');

}


// ===============================================================
// LOAD EDIT
// ===============================================================

function loadCashInOutById(id) {

    $.ajax({

        url: getBaseUrl() + "GetCashInOutById",

        type: "GET",

        data: {
            CashInOutId: id
        },

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;

            }

            const d = res.data;

            // reset first

            resetUpdateCashInOutPaymentTransactionType();

            // hidden id

            $('#UpdateCashInOutId').val(d.cashInOutId);

            // Amount

            $('#updateCashInOutModal input[name="Amount"]')
                .val(d.amount);

            // Date

            $('#updateCashInOutModal input[name="Date"]')
                .val(d.date ? d.date.substring(0, 10) : '');

            // Description

            $('#updateCashInOutModal textarea[name="Description"]')
                .val(d.description);

            // Cascade

            $('#UpdateCashInOutType')
                .val(d.cashInOutType)
                .trigger('change');

            $('#UpdateCashInOutPaymentTransactionType')
                .val(d.paymentTransactionType)
                .trigger('change');

            $('#UpdateCashInOutSourceMode')
                .val(d.sourceMode)
                .trigger('change');

            // Related dropdowns

            $('#UpdateCashInOutBankId')
                .val(d.bankId);

            $('#UpdateCashInOutDebtorWrapper select')
                .val(d.debtorId);

            $('#UpdateCashInOutSupplierWrapper select')
                .val(d.supplierId);

            // Show modal

            $('#updateCashInOutModal').modal('show');

        },

        error: function () {

            toastr.error('Unable to load Cash In Out.');

        }

    });

}