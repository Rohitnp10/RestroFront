$(document).ready(function () {


    initCashInOutCascade();

});

// =====================================================================
// CASCADING FIELD LOGIC
//
// Step 1: CashInOutType (.cashinoutoption) selected -> show Payment/Received (.paymentreceived)
// Step 2: Payment/Received selected:
//         - "Payment"  -> show Source Mode (.sourcemode) with all 4 options: Debtor, Supplier, Bank, Other
//         - "Received" -> show Source Mode (.sourcemode) but restrict options to Debtor + Other only
// Step 3: Source Mode selected -> show exactly one of:
//         - "Bank"     -> .banklists
//         - "Debtor"   -> .debtorlists (#CashInOutDebtorWrapper)
//         - "Supplier" -> .supplierlists (#CashInOutSupplierWrapper)
//         - "Other"    -> nothing
// =====================================================================

function initCashInOutCascade() {

    // Step 1: Cash In / Cash Out selected
    $(document).on('change', '#CashInOutType', function () {

        const selectedValue = $(this).val();

        $('.paymentreceived').toggleClass('d-none', !selectedValue);

        if (!selectedValue) {
            resetCashInOutPaymentTransactionType();
            $paymentType.val("");
            $paymentType.find('option').prop('disabled', false).show();
            $('.paymentreceived').addClass('d-none');
            return;
        }

        const $paymentType = $('#CashInOutPaymentTransactionType');

        // Enable and show all options first
        $paymentType.find('option').prop('disabled', false).show();

        if (selectedValue === "1") {
            // Cash In -> Only Received
            $paymentType.find('option[value="1"]').prop('disabled', true).hide(); // Payment
        }
        else if (selectedValue === "2") {
            // Cash Out -> Only Payment
            $paymentType.find('option[value="2"]').prop('disabled', true).hide(); // Received
        }
    });

    // Step 2: Payment / Received selected
    $(document).on('change', '#CashInOutPaymentTransactionType', function () {
        const value = $(this).find(':selected').data('type');

        resetCashInOutSourceMode();

        if (!value) {
            $('.sourcemode').addClass('d-none');
            return;
        }

        $('.sourcemode').removeClass('d-none');

        const $sourceModeSelect = $('#CashInOutSourceMode');
        const $supplierOption = $sourceModeSelect.find('option[value="Supplier"]');
        const $bankOption = $sourceModeSelect.find('option[value="Bank"]');
        const $debtorOption = $sourceModeSelect.find('option[value="Debtor"]');

        if (value === 'Received') {

            // Received: only Debtor and Other are valid - hide/disable Supplier and Bank
            $supplierOption.prop('disabled', true).hide();
            $bankOption.prop('disabled', true).hide();
            $debtorOption.prop('disabled', false).show();


        } else {

            // Payment: all 4 options available
            $supplierOption.prop('disabled', false).show();
            $bankOption.prop('disabled', false).show();
            $debtorOption.prop('disabled', true).hide();
        }

        $sourceModeSelect.val('');
    });

    // Step 3: Source Mode selected
    $(document).on('change', '#CashInOutSourceMode', function () {

        const mode = $(this).val();

        $('.banklists').addClass('d-none');
        $('#CashInOutDebtorWrapper').addClass('d-none');
        $('#CashInOutSupplierWrapper').addClass('d-none');

        resetCashInOutCounterpartySelects();

        if (mode === 'Bank') {
            $('.banklists').removeClass('d-none');
        } else if (mode === 'Debtor') {
            $('#CashInOutDebtorWrapper').removeClass('d-none');
        } else if (mode === 'Supplier') {
            $('#CashInOutSupplierWrapper').removeClass('d-none');
        }
        // "Other" -> no additional select shown
    });
}

function resetCashInOutPaymentTransactionType() {
    $('#CashInOutPaymentTransactionType').val('');
    $('.sourcemode').addClass('d-none');
    resetCashInOutSourceMode();
}

function resetCashInOutSourceMode() {
    $('#CashInOutSourceMode').val('');
    $('.banklists').addClass('d-none');
    $('#CashInOutDebtorWrapper').addClass('d-none');
    $('#CashInOutSupplierWrapper').addClass('d-none');
    resetCashInOutCounterpartySelects();
}

function resetCashInOutCounterpartySelects() {
    $('.banklists select').val('');
    $('#CashInOutDebtorWrapper select').val('');
    $('#CashInOutSupplierWrapper select').val('');
}

