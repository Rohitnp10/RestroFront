let advancePaymentDetails = [];

$(document).on(
    'click',
    '[data-bs-target="#AdvanceDebtorPaymentModal"]',
    function () {
        var debtorId = $(this).data('debtor-id');
        $("#MapSelectedDebtorId").val(debtorId);
        resetadvancePaymentRows();

        loadAdvancePaymentOptions();
    });




// ======================================
// PAYMENT OPTIONS
// ======================================

function loadAdvancePaymentOptions() {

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

            $(".advance-payment-option")
                .html(html);

            if (cashValue) {

                $(".advance-payment-option")
                    .val(cashValue)
                    .trigger("change");
            }

            $(".advance-payment-amount")
                .val(0);
        }
    });
}


// ======================================
// PROVIDER CHANGE
// ======================================

$(document).on(
    "change",
    ".advance-payment-option",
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

            loadadvancedebtor();

            $(".advance-epay-container").hide();
            $(".advance-pos-card-container").hide();
        }

        else if (alias === "poscard") {

            loadAdvancePosCard();

            $(".advance-pos-epay-container").hide();
            $(".advance-pos-debtor-container").hide();
        }

        else if (alias === "epay") {

            loadadvanceEpay();
            $(".advance-debtor-container").hide();
            $(".advance-pos-card-container").hide();
        } else {

            $(".advance-debtor-container")
                .hide();

            $(".advance-epay-container")
                .hide();
            $(".advance-pos-card-container").hide();

        }
    });


// ======================================
// debtorS
// ======================================

function loadadvancedebtor() {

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

            $(".advance-debtor-provider-select")
                .html(html);

            $(".advance-debtor-container")
                .show();
        }
    });
}



// ======================================
// POSCARD
// ======================================

function loadAdvancePosCard() {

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

            $(".advance-pos-card-provider-select")
                .html(html);

            $(".advance-pos-card-container")
                .show();
        }
    });
}



// ======================================
// EPAY
// ======================================

function loadadvanceEpay() {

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

            $(".advance-epay-provider-select")
                .html(html);

            $(".advance-epay-container")
                .show();
        }
    });
}


// ======================================
// ADD PAYMENT
// ======================================

$(document).on(
    "click",
    ".advance-add-payment",
    function () {

        let paymentOptionsId =
            Number(
                $(".advance-payment-option").val()
            ) || 0;

        let paymentName =
            $(".advance-payment-option option:selected")
                .text()
                .trim();

        let paymentAlias =
            (
                $(".advance-payment-option option:selected")
                    .data("alias")
                || ""
            )
                .toLowerCase();

        let amount =
            Number(
                $(".advance-payment-amount")
                    .val()
            ) || 0;

        let remarks =
            $(".advance-payment-remarks")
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
                    $(".advance-debtor-provider-select")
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
                    $(".advance-epay-provider-select")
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
                    $(".advance-pos-card-provider-select")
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
                advancePaymentDetails.some(
                    x =>
                        Number(x.epayId)
                        ===
                        Number(epayId)
                );
        }
        else if (paymentAlias === "debtors") {

            isDuplicate =
                advancePaymentDetails.some(
                    x =>
                        Number(x.debtorId)
                        ===
                        Number(debtorId)
                );
        }
        else if (paymentAlias === "poscard") {

            isDuplicate =
                advancePaymentDetails.some(
                    x =>
                        Number(x.posCardId)
                        ===
                        Number(posCardId)
                );
        }
        else {

            isDuplicate =
                advancePaymentDetails.some(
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
                $(".advance-debtor-provider-select option:selected")
                    .text()
                    .trim();
        }

        if (paymentAlias === "epay") {

            displayName =
                "EPay - " +
                $(".advance-epay-provider-select option:selected")
                    .text()
                    .trim();
        }

        if (paymentAlias === "poscard") {

            displayName =
                "Card - " +
                $(".advance-pos-card-provider-select option:selected")
                    .text()
                    .trim();
        }

        advancePaymentDetails.push({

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

        renderadvancePayments();

        resetAdvanceInputs();

        calculateAdvanceTotalAmount();
    });


// ======================================
// RENDER PAYMENTS
// ======================================

function renderadvancePayments() {

    let html = "";

    advancePaymentDetails.forEach((x, index) => {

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
                    class="btn btn-danger btn-sm remove-advance-payment"
                    data-index="${index}">

                    <i class="bi bi-trash"></i>

                </button>

            </div>

        </div>`;
    });

    $(".advance-bill-details")
        .html(html);
}


// ======================================
// REMOVE PAYMENT
// ======================================

$(document).on(
    "click",
    ".remove-advance-payment",
    function () {

        let index =
            $(this).data("index");

        advancePaymentDetails.splice(
            index,
            1
        );

        renderadvancePayments();

        CalculateadvanceRemainingAmount();
    });


// ======================================
// TOTALS
// ======================================

function getadvancePaidAmount() {

    return advancePaymentDetails.reduce(

        (sum, x) =>
            sum +
            Number(
                x.billSummaryAmount || 0
            ),

        0
    );
}

function getadvanceTotalAmount() {

    return parseFloat(

        $("#advance-modal-total")
            .text()
            .replace(/[^\d.-]/g, '')

    ) || 0;
}



// ======================================
// RESET
// ======================================

function resetAdvanceInputs() {

    $(".advance-payment-option")
        .val("");

    $(".advance-debtor-provider-select")
        .val("");

    $(".advance-epay-provider-select")
        .val("");

    $(".advance-debtor-container")
        .hide();
    $(".advance-pos-card-container")
        .hide();

    $(".advance-epay-container")
        .hide();

    $(".advance-payment-amount")
        .val("");

    $(".advance-payment-remarks")
        .val("");
}

function resetadvancePaymentRows() {

    advancePaymentDetails = [];

    $(".advance-bill-details")
        .empty();

    resetAdvanceInputs();

    $("#DisplayadvanceTotalBillAmount")
        .text("0.00");
}

function calculateAdvanceTotalAmount() {
    let totalAmt = getadvancePaidAmount();
    $("#DisplayadvanceTotalBillAmount")
        .text(totalAmt);
}