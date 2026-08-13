let paymentDetails = [];

$(document).on(
    'click',
    '[data-bs-target="#PaymentModal"]',
    function () {

        resetPosPaymentRows();

        loadPosBillSummary();

        loadPosPaymentOptions();
    });


// ======================================
// BILL SUMMARY
// ======================================

function loadPosBillSummary() {

    let subTotal =
        parseFloat(
            $("#POSOrdersNetAmount")
                .text()
                .replace(/[^\d.-]/g, '')
        ) || 0;

    let discount =
        parseFloat(
            $("#POSOrdersDiscountAmount")
                .text()
                .replace(/[^\d.-]/g, '')
        ) || 0;

    let tax =
        parseFloat(
            $("#POSOrdersTaxAmount")
                .text()
                .replace(/[^\d.-]/g, '')
        ) || 0;

    let total =
        parseFloat(
            $("#POSOrdersTotalAmount")
                .text()
                .replace(/[^\d.-]/g, '')
        ) || 0;

    $("#modal-subtotal")
        .text(`Rs ${subTotal.toFixed(2)}`);

    $("#modal-discount")
        .text(`Rs ${discount.toFixed(2)}`);

    $("#modal-tax")
        .text(`Rs ${tax.toFixed(2)}`);

    $("#pos-modal-total")
        .text(`Rs ${total.toFixed(2)}`);

    CalculatePosRemainingAmount();
}


// ======================================
// PAYMENT OPTIONS
// ======================================

function loadPosPaymentOptions() {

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

            res.data.items.forEach(x => {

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

            $(".pos-payment-option")
                .html(html);

            if (cashValue) {

                $(".pos-payment-option")
                    .val(cashValue)
                    .trigger("change");
            }

            $(".pos-payment-amount")
                .val(
                    getPosTotalAmount()
                        .toFixed(2)
                );
        }
    });
}


// ======================================
// PROVIDER CHANGE
// ======================================

$(document).on(
    "change",
    ".pos-payment-option",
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

            loadPosdebtor();

            $(".pos-epay-container").hide();
            $(".pos-card-container").hide();

        }

       else if (alias === "poscard") {

            loadPosCard();

            $(".pos-epay-container").hide();
            $(".pos-debtor-container").hide();
        }

        else if (alias === "epay") {

            loadPosEpay();
            $(".pos-debtor-container").hide();
            $(".pos-card-container").hide();

        } else {

            $(".pos-debtor-container").hide();
            $(".pos-card-container").hide();
            $(".pos-epay-container") .hide();
        }
    });


// ======================================
// debtorS
// ======================================

function loadPosdebtor() {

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

            $(".pos-debtor-provider-select")
                .html(html);

            $(".pos-debtor-container")
                .show();
        }
    });
}



// ======================================
// POSCARD
// ======================================

function loadPosCard() {

    ajaxGet({

        url: getBaseUrl() + "GetAllPosCards",

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;
            }

            let html = `
                <option value="">
                    Select Pos Card
                </option>`;

            res.data.items.forEach(x => {

                html += `
                    <option value="${x.posCardId}">
                        ${x.name}
                    </option>`;
            });

            $(".pos-card-provider-select")
                .html(html);

            $(".pos-card-container")
                .show();
        }
    });
}


// ======================================
// EPAY
// ======================================

function loadPosEpay() {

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

            $(".pos-epay-provider-select")
                .html(html);

            $(".pos-epay-container")
                .show();
        }
    });
}


// ======================================
// ADD PAYMENT
// ======================================

$(document).on(
    "click",
    ".pos-add-payment",
    function () {

        let paymentOptionsId =
            Number(
                $(".pos-payment-option").val()
            ) || 0;

        let paymentName =
            $(".pos-payment-option option:selected")
                .text()
                .trim();

        let paymentAlias =
            (
                $(".pos-payment-option option:selected")
                    .data("alias")
                || ""
            )
                .toLowerCase();

        let amount =
            Number(
                $(".pos-payment-amount")
                    .val()
            ) || 0;

        let remarks =
            $(".payment-remarks")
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
                    $(".pos-debtor-provider-select")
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
                    $(".pos-epay-provider-select")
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
                    $(".pos-card-provider-select")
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
                paymentDetails.some(
                    x =>
                        Number(x.epayId)
                        ===
                        Number(epayId)
                );
        }
        else if (paymentAlias === "debtors") {

            isDuplicate =
                paymentDetails.some(
                    x =>
                        Number(x.debtorId)
                        ===
                        Number(debtorId)
                );
        }
        else if (paymentAlias === "poscard") {

            isDuplicate =
                paymentDetails.some(
                    x =>
                        Number(x.posCardId)
                        ===
                        Number(posCardId)
                );
        }
        else {

            isDuplicate =
                paymentDetails.some(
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

        if (
            getPosPaidAmount() + amount >
            getPosTotalAmount()
        ) {

            toastr.error(
                "Payment amount cannot exceed total amount"
            );

            return;
        }

        let displayName =
            paymentName;

        if (paymentAlias === "debtors") {

            displayName =
                "debtor - " +
                $(".pos-debtor-provider-select option:selected")
                    .text()
                    .trim();
        }

        if (paymentAlias === "epay") {

            displayName =
                "EPay - " +
                $(".pos-epay-provider-select option:selected")
                    .text()
                    .trim();
        }

        if (paymentAlias === "poscard") {

            displayName =
                "Card - " +
                $(".pos-card-provider-select option:selected")
                    .text()
                    .trim();
        }

        paymentDetails.push({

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

        renderPosPayments();

        resetInputs();

        CalculatePosRemainingAmount();
    });


// ======================================
// RENDER PAYMENTS
// ======================================

function renderPosPayments() {

    let html = "";

    paymentDetails.forEach((x, index) => {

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
                    class="btn btn-danger btn-sm remove-payment"
                    data-index="${index}">

                    <i class="bi bi-trash"></i>

                </button>

            </div>

        </div>`;
    });

    $(".pos-bill-details")
        .html(html);
}


// ======================================
// REMOVE PAYMENT
// ======================================

$(document).on(
    "click",
    ".remove-payment",
    function () {

        let index =
            $(this).data("index");

        paymentDetails.splice(
            index,
            1
        );

        renderPosPayments();

        CalculatePosRemainingAmount();
    });


// ======================================
// TOTALS
// ======================================

function getPosPaidAmount() {

    return paymentDetails.reduce(

        (sum, x) =>
            sum +
            Number(
                x.billSummaryAmount || 0
            ),

        0
    );
}

function getPosTotalAmount() {

    return parseFloat(

        $("#pos-modal-total")
            .text()
            .replace(/[^\d.-]/g, '')

    ) || 0;
}

function CalculatePosRemainingAmount() {

    let remaining =
        getPosTotalAmount()
        -
        getPosPaidAmount();

    if (remaining < 0)
        remaining = 0;

    $("#DisplayPosBillRemainingBillAmount")
        .text(
            remaining.toFixed(2)
        );

    $(".pos-add-payment")
        .prop(
            "disabled",
            remaining <= 0
        );
}


// ======================================
// RESET
// ======================================

function resetInputs() {

    $(".pos-payment-option")
        .val("");

    $(".pos-debtor-provider-select")
        .val("");

    $(".pos-epay-provider-select")
        .val("");

    $(".pos-debtor-container")
        .hide();

    $(".pos-epay-container")
        .hide();

    $(".pos-payment-amount")
        .val("");

    $(".payment-remarks")
        .val("");
}

function resetPosPaymentRows() {

    paymentDetails = [];

    $(".pos-bill-details")
        .empty();

    resetInputs();

    $("#DisplayPosBillRemainingBillAmount")
        .text("0.00");
}