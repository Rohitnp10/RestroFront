let receivablePaymentDetails = [];

$(document).on(
    'click',
    '[data-bs-target="#ReceivableDebtorPaymentModal"]',
    function () {
        var debtorId = $(this).data('debtor-id');
        var debtorName = $(this).data('debtor-name');
        var status = $(this).data('status');
        var dueAmount = $(this).data('net-balance');
        if (status.toLowerCase() === "advance" || status.toLowerCase() === "settled") {

            setTimeout(function () {
                var modal = bootstrap.Modal.getInstance(
                    document.getElementById('ReceivableDebtorPaymentModal')
                );
                Toast.info("There is no Due Amount. You could perform Advance Transaction");

                if (modal) {
                    modal.hide();
                }
            }, 1000);
        }
        $("#MapDebtorDueAmount").val(dueAmount);
        $("#MapSelectedReceivableDebtorId").val(debtorId);
        $("#ReceivableDebtorName").text(debtorName);
        resetreceivablePaymentRows();

        loadReceivablePaymentOptions();
    });




// ======================================
// PAYMENT OPTIONS
// ======================================

function loadReceivablePaymentOptions() {

    ajaxGet({

        url: getBaseUrl() + "PaymentOptions",

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            let html = `
                <option value="">
                    Select Provider
                </option>`;

            let cashValue = "";

            const paymentOptions = res.data.items.filter(
                x => (x.alias || "").toLowerCase() !== "debtors"
            );

            paymentOptions.forEach(x => {

                html += `
                    <option
                        value="${x.paymentOptionsId}"
                        data-alias="${(x.alias || '').toLowerCase()}">

                        ${x.name}

                    </option>`;

                if (
                    (x.alias || '')
                        .toLowerCase() === 'cash'
                ) {
                    cashValue =
                        x.paymentOptionsId;
                }
            });

            $(".receivable-payment-option")
                .html(html);

            if (cashValue) {

                $(".receivable-payment-option")
                    .val(cashValue)
                    .trigger("change");
            }

            $(".receivable-payment-amount")
                .val(0);
        }
    });
}


// ======================================
// PROVIDER CHANGE
// ======================================

$(document).on(
    "change",
    ".receivable-payment-option",
    function () {

        let alias =
            (
                $(this)
                    .find(":selected")
                    .data("alias")
                || ""
            )
                .toLowerCase();


        if (alias === "debtors") {

            loadreceivabledebtor();

            $(".receivable-epay-container")
                .hide();
            $(".receivable-pos-card-container").hide();

        }

        else if (alias === "epay") {

            loadreceivableEpay();
            $(".receivable-debtor-container")
                .hide();
            $(".receivable-pos-card-container").hide();

        }
        else if (alias === "poscard") {

            loadReceivablePosCard();

            $(".receivable-pos-epay-container").hide();
            $(".receivable-pos-debtor-container").hide();
        }

        else {

            $(".receivable-debtor-container")
                .hide();

            $(".receivable-epay-container")
                .hide();
            $(".receivable-pos-card-container").hide();

        }
    });


// ======================================
// debtorS
// ======================================

function loadreceivabledebtor() {

    ajaxGet({

        url: getBaseUrl() + "GetAllDebtors",

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;
            }

            let html = `
                <option value="">
                    Select debtor
                </option>`;

            res.data.items.forEach(x => {

                html += `
                    <option value="${x.debtorId}">
                        ${x.name}
                    </option>`;
            });

            $(".receivable-debtor-provider-select")
                .html(html);

            $(".receivable-debtor-container")
                .show();
        }
    });
}



// ======================================
// POSCARD
// ======================================

function loadReceivablePosCard() {

    ajaxGet({

        url: getBaseUrl() + "GetAllPosCards",

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;
            }

            let html = `
                <option value="">
                    Select Card
                </option>`;

            res.data.items.forEach(x => {

                html += `
                    <option value="${x.posCardId}">
                        ${x.name}
                    </option>`;
            });

            $(".receivable-pos-card-provider-select")
                .html(html);

            $(".receivable-pos-card-container")
                .show();
        }
    });
}




// ======================================
// EPAY
// ======================================

function loadreceivableEpay() {

    ajaxGet({

        url: getBaseUrl() + "GetAllEpays",

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;
            }

            let html = `
                <option value="">
                    Select EPay
                </option>`;

            res.data.items.forEach(x => {

                html += `
                    <option value="${x.epayId}">
                        ${x.name}
                    </option>`;
            });

            $(".receivable-epay-provider-select")
                .html(html);

            $(".receivable-epay-container")
                .show();
        }
    });
}


// ======================================
// ADD PAYMENT
// ======================================

$(document).on(
    "click",
    ".receivable-add-payment",
    function () {

        let paymentOptionsId =
            Number(
                $(".receivable-payment-option").val()
            ) || 0;

        let paymentName =
            $(".receivable-payment-option option:selected")
                .text()
                .trim();

        let paymentAlias =
            (
                $(".receivable-payment-option option:selected")
                    .data("alias")
                || ""
            )
                .toLowerCase();

        let amount =
            Number(
                $(".receivable-payment-amount")
                    .val()
            ) || 0;

        let remarks =
            $(".receivable-payment-remarks")
                .val()
                .trim();

        let debtorId = null;
        let epayId = null;
        let posCardId = null;


        if (!paymentOptionsId) {

            toastr.error(
                "Please select provider"
            );

            return;
        }

        if (amount <= 0) {

            toastr.error(
                "Amount must be greater than zero"
            );

            return;
        }

        if (paymentAlias === "debtors") {

            debtorId =
                Number(
                    $(".receivable-debtor-provider-select")
                        .val()
                ) || null;

            if (!debtorId) {

                toastr.error(
                    "Please select debtor"
                );

                return;
            }
        }

        if (paymentAlias === "epay") {

            epayId =
                Number(
                    $(".receivable-epay-provider-select")
                        .val()
                ) || null;

            if (!epayId) {

                toastr.error(
                    "Please select EPay"
                );

                return;
            }
        }

        if (paymentAlias === "poscard") {

            posCardId =
                Number(
                    $(".receivable-pos-card-provider-select")
                        .val()
                ) || null;

            if (!posCardId) {

                toastr.error(
                    "Please select Pos Card"
                );

                return;
            }
        }

        let isDuplicate = false;

        if (paymentAlias === "epay") {

            isDuplicate =
                receivablePaymentDetails.some(
                    x =>
                        Number(x.epayId)
                        ===
                        Number(epayId)
                );
        }
        else if (paymentAlias === "debtors") {

            isDuplicate =
                receivablePaymentDetails.some(
                    x =>
                        Number(x.debtorId)
                        ===
                        Number(debtorId)
                );
        }
        else if (paymentAlias === "poscard") {

            isDuplicate =
                receivablePaymentDetails.some(
                    x =>
                        Number(x.posCardId)
                        ===
                        Number(posCardId)
                );
        }
        else {

            isDuplicate =
                receivablePaymentDetails.some(
                    x =>
                        Number(x.paymentOptionsId)
                        ===
                        Number(paymentOptionsId)
                );
        }

        if (isDuplicate) {

            toastr.error(
                "Payment provider already selected"
            );

            return;
        }

       

        let displayName =
            paymentName;

        if (paymentAlias === "debtors") {

            displayName =
                "debtor - " +
                $(".receivable-debtor-provider-select option:selected")
                    .text()
                    .trim();
        }

        if (paymentAlias === "epay") {

            displayName =
                "EPay - " +
                $(".receivable-epay-provider-select option:selected")
                    .text()
                    .trim();
        }

        if (paymentAlias === "poscard") {

            displayName =
                "Card - " +
                $(".receivable-pos-card-provider-select option:selected")
                    .text()
                    .trim();
        }

        receivablePaymentDetails.push({

            paymentOptionsId,

            debtorId,

            epayId,

            posCardId,

            paymentName:
                displayName,

            billSummaryAmount:
                amount,

            remarks
        });

        renderreceivablePayments();

        resetInputs();

        calculateTotalAmount();
    });


// ======================================
// RENDER PAYMENTS
// ======================================

function renderreceivablePayments() {

    let html = "";

    receivablePaymentDetails.forEach((x, index) => {

        html += `

        <div class="border rounded p-3 mb-2">

            <div class="d-flex justify-content-between">

                <div>

                    <strong>
                        ${x.paymentName}
                    </strong>

                    <div>
                        Rs ${Number(x.billSummaryAmount).toFixed(2)}
                    </div>

                    ${x.remarks
                ? `<small>${x.remarks}</small>`
                : ''
            }

                </div>

                <button
                    type="button"
                    class="btn btn-danger btn-sm remove-receivable-payment"
                    data-index="${index}">

                    <i class="bi bi-trash"></i>

                </button>

            </div>

        </div>`;
    });

    $(".receivable-bill-details")
        .html(html);
}


// ======================================
// REMOVE PAYMENT
// ======================================

$(document).on(
    "click",
    ".remove-receivable-payment",
    function () {

        let index =
            $(this).data("index");

        receivablePaymentDetails.splice(
            index,
            1
        );

        renderreceivablePayments();

        CalculatereceivableRemainingAmount();
    });


// ======================================
// TOTALS
// ======================================

function getreceivablePaidAmount() {

    return receivablePaymentDetails.reduce(

        (sum, x) =>
            sum +
            Number(
                x.billSummaryAmount || 0
            ),

        0
    );
}

function getreceivableTotalAmount() {

    return parseFloat(

        $("#receivable-modal-total")
            .text()
            .replace(/[^\d.-]/g, '')

    ) || 0;
}



// ======================================
// RESET
// ======================================

function resetInputs() {

    $(".receivable-payment-option")
        .val("");

    $(".receivable-debtor-provider-select")
        .val("");

    $(".receivable-epay-provider-select")
        .val("");

    $(".receivable-debtor-container")
        .hide();

    $(".receivable-epay-container")
        .hide();

    $(".receivable-payment-amount")
        .val("");

    $(".receivable-payment-remarks")
        .val("");
}

function resetreceivablePaymentRows() {

    receivablePaymentDetails = [];

    $(".receivable-bill-details")
        .empty();

    resetInputs();

    $("#DisplayreceivableTotalBillAmount")
        .text("0.00");
}

function calculateTotalAmount() {
    let totalAmt = getreceivablePaidAmount();
    $("#DisplayreceivableTotalBillAmount")
        .text(totalAmt);
}

