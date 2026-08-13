let splitPaymentDetails = [];

$(document).on(
    'click',
    '[data-bs-target="#posPaymentModal"]',
    function () {
        resetPaymentRows();

        renderSelectedSplitItems();

        calculateSplitBillTotal();

        loadPaymentOptions();
    });



// ==============================
// PAYMENT OPTIONS
// ==============================

function loadPaymentOptions() {

    ajaxGet({

        url: getBaseUrl() + 'PaymentOptions',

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
                    <option value="${x.paymentOptionsId}" data-alias="${(x.alias || '').toLowerCase()}">
                        ${x.name}
                    </option>`;

                if (x.name.toLowerCase() === "cash") {
                    cashValue = x.paymentOptionsId;
                }
            });

            $(".payment-split-option").html(html);

            // Auto select Cash
            if (cashValue) {

                $(".payment-split-option")
                    .val(cashValue)
                    .trigger("change");
            }

            // Auto fill total amount
            let subTotal = parseFloat(
                $("#PosSplitUiSubTotalAmt")
                    .text()
                    .replace(/[^\d.-]/g, '')
            ) || 0;

            let totalAmount =
                subTotal + (subTotal * 0.13);

            $(".pos-split-payment-amount")
                .val(totalAmount.toFixed(2));
        },

        error: function () {

            toastr.error(
                "Failed to load payment options"
            );
        }
    });
}



// ==============================
// SELECTED SPLIT ITEMS
// ==============================

function renderSelectedSplitItems() {

    let html = '';

    let grandTotal = 0;

    $('.split-checkbox:checked').each(function () {

        const row =
            $(this).closest('.split-row');

        const orderDetailId =
            row.data('orderdetailid');

        const itemName =
            row.find('.fw-semibold')
                .first()
                .text()
                .trim();

        const unitPrice =
            parseFloat(
                row.data('unitprice')
            ) || 0;

        const qty =
            parseInt(
                row.find('.split-qty').val()
            ) || 0;

        const totalAmount =
            unitPrice * qty;

        let addons = [];

        row.find('.badge').each(function () {

            let text =
                $(this).text().trim();

            if (text)
                addons.push(text);
        });

        grandTotal += totalAmount;

        html += `

        <div class="border rounded p-2 mb-2"
             data-orderdetailid="${orderDetailId}">

            <div class="d-flex justify-content-between">

                <strong>
                    ${itemName}
                </strong>

                <span class="fw-bold">
                    Rs ${totalAmount.toFixed(2)}
                </span>

            </div>

            <div class="small text-muted">
                Order Detail Id:
                ${orderDetailId}
            </div>

            <div class="small text-muted">
                Unit Price:
                Rs ${unitPrice.toFixed(2)}
            </div>

            <div class="small text-muted">
                Quantity:
                ${qty}
            </div>

            ${addons.length > 0
                ?
                `
                <div class="mt-2">

                    <small>
                        Addons / Toppings
                    </small>

                    <div>

                    ${addons.map(a =>

                    `<span class="badge bg-primary me-1">
                        ${a}
                    </span>`

                ).join("")}

                    </div>

                </div>
                `
                :
                ""
            }

        </div>`;
    });


    if (!html) {

        html = `
        <div class="text-center text-muted">
            No items selected
        </div>`;
    }
    else {

        html += `

        <div class="border-top mt-2 pt-2">

            <div class="d-flex justify-content-between fw-bold">

                <span>Total</span>

                <span id="PosSplitUiSubTotalAmt">
                    Rs ${grandTotal.toFixed(2)}
                </span>

            </div>

        </div>`;
    }


    $(".paymentview-splitOrderItems")
        .html(html);


    $("#pos-split-bill-modal-total")
        .text(
            `Rs ${(grandTotal + (grandTotal * 0.13)).toFixed(2)}`
        );

    CalculateRemainingAmount();
}



// ==============================
// PROVIDER CHANGE
// ==============================

$(document).on(
    "change",
    ".payment-split-option",
    function () {

        let text =
            $(this)
                .find(":selected")
                .text()
                .replace(/\s+/g, ' ')
                .trim();

        if (text.toLowerCase() === "debtors") {

            $(".epay-split-container")
                .hide();
            $(".card-split-container")
                .hide();
            loaddebtor();

        }
        else if (text.toLowerCase() === "epay") {
            $(".debtor-split-container")
                .hide();
            $(".card-split-container")
                .hide();
            loadEpay();

        }
        else if (text.toLowerCase() === "pos card") {
            $(".epay-split-container")
                .hide();
            $(".debtor-split-container")
                .hide();
            loadSplitPosCard();

        }
        else {

            $(".debtor-split-container")
                .hide();
            $(".epay-split-container")
                .hide();
            $(".card-split-container")
                .hide();
        }
    });



// ==============================
// LOAD debtorS
// ==============================

function loaddebtor() {

    ajaxGet({

        url: getBaseUrl() + "GetAllDebtors",

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;
            }

            loadSelectdebtors(
                res.data.items
            );
        },

        error: function () {

            toastr.error(
                "Failed loading debtors"
            );
        }
    });
}


function loadSelectdebtors(data) {

    let html = `
        <option value="">
            Select debtor
        </option>`;

    data.forEach(x => {

        html += `
        <option value="${x.debtorId}">
            ${x.name}
        </option>`;
    });

    $(".debtor-split-provider-select")
        .html(html);

    $(".debtor-split-container")
        .show();
}




// ==============================
// LOAD EPAY
// ==============================

function loadEpay() {

    ajaxGet({

        url: getBaseUrl() + "GetAllEpays",

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;
            }

            loadSelectEpay(
                res.data.items
            );
        },

        error: function () {

            toastr.error(
                "Failed loading debtors"
            );
        }
    });
}


function loadSelectEpay(data) {

    let html = `
        <option value="">
            Select Epay
        </option>`;

    data.forEach(x => {

        html += `
        <option value="${x.epayId}">
            ${x.name}
        </option>`;
    });

    $(".epay-split-provider-select")
        .html(html);

    $(".epay-split-container")
        .show();
}



// ==============================
// LOAD POSCARD
// ==============================

function loadSplitPosCard() {

    ajaxGet({

        url: getBaseUrl() + "GetAllPosCards",

        success: function (res) {

            if (!res.success) {

                toastr.error(res.message);
                return;
            }

            loadSelectPosCard(
                res.data.items
            );


        }
    });
}


function loadSelectPosCard(data) {

    let html = `
        <option value="">
            Select Card
        </option>`;

    data.forEach(x => {

        html += `
        <option value="${x.posCardId}">
            ${x.name}
        </option>`;
    });

    $(".card-split-provider-select")
        .html(html);

    $(".card-split-container")
        .show();
}



// ==============================
// ADD PAYMENT
// ==============================

$(document).on(
    "click",
    ".pos-split-add-payment-row",
    function () {

        let paymentOptionsId =
            Number(
                $(".payment-split-option").val()
            ) || 0;

        let paymentName =
            $(".payment-split-option option:selected")
                .text()
                .trim();

        let paymentAlias =
            (
                $(".payment-split-option option:selected")
                    .data("alias")
                || ""
            )
                .toString()
                .toLowerCase();

        let amount =
            Number(
                $(".pos-split-payment-amount")
                    .val()
            ) || 0;

        let remarks =
            $(".payment-split-remarks")
                .val()
                .trim();

        let debtorId = null;
        let epayId = null;
        let posCardId = null;


        if (paymentOptionsId <= 0) {

            toastr.error(
                "Please select payment provider"
            );

            return;
        }

        if (amount <= 0) {

            toastr.error(
                "Amount must be greater than zero"
            );

            return;
        }


        // =========================
        // debtor
        // =========================

        if (paymentAlias === "debtors") {

            debtorId =
                Number(
                    $(".debtor-split-provider-select")
                        .val()
                ) || null;

            if (!debtorId) {

                toastr.error(
                    "Please select debtor"
                );

                return;
            }
        }


        // =========================
        // EPay
        // =========================

        if (paymentAlias === "epay") {

            epayId =
                Number(
                    $(".epay-split-provider-select")
                        .val()
                ) || null;

            if (!epayId) {

                toastr.error(
                    "Please select EPay"
                );

                return;
            }
        }


        // =========================
        // PosCard
        // =========================

        if (paymentAlias === "poscard") {

            posCardId =
                Number(
                    $(".card-split-provider-select")
                        .val()
                ) || null;

            if (!posCardId) {

                toastr.error(
                    "Please select Pos Card"
                );

                return;
            }
        }



        // =========================
        // Duplicate Validation
        // =========================

        let isDuplicate = false;

        if (paymentAlias === "epay") {

            isDuplicate =
                splitPaymentDetails.some(
                    x =>
                        Number(x.epayId)
                        ===
                        Number(epayId)
                );
        }
        else if (paymentAlias === "debtors") {

            isDuplicate =
                splitPaymentDetails.some(
                    x =>
                        Number(x.debtorId)
                        ===
                        Number(debtorId)
                );
        }
        else if (paymentAlias === "poscard") {

            isDuplicate =
                splitPaymentDetails.some(
                    x =>
                        Number(x.posCardId)
                        ===
                        Number(posCardId)
                );
        }
        else {

            isDuplicate =
                splitPaymentDetails.some(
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


        // =========================
        // Amount Validation
        // =========================

        if (
            getPaidAmount() + amount >
            getTotalAmount()
        ) {

            toastr.error(
                "Payment amount cannot exceed total"
            );

            return;
        }


        // =========================
        // Display Name
        // =========================

        let displayPaymentName =
            paymentName;

        if (paymentAlias === "debtors") {

            displayPaymentName =
                "debtor - " +
                $(".debtor-split-provider-select option:selected")
                    .text()
                    .trim();
        }

        if (paymentAlias === "epay") {

            displayPaymentName =
                "EPay - " +
                $(".epay-split-provider-select option:selected")
                    .text()
                    .trim();
        }
        if (paymentAlias === "poscard") {

            displayName =
                "Card - " +
                $(".card-split-provider-select option:selected")
                    .text()
                    .trim();
        }

        // =========================
        // Add
        // =========================

        splitPaymentDetails.push({

            paymentOptionsId,

            debtorId,

            epayId,

            posCardId,

            paymentName:
                displayPaymentName,

            billSummaryAmount:
                amount,

            remarks
        });


        renderPayments();

        resetPaymentInputs();

        CalculateRemainingAmount();
    });



// ==============================
// RENDER PAYMENTS
// ==============================

function renderPayments() {

    let html = "";

    splitPaymentDetails.forEach((x, index) => {

        html += `

        <div class="border rounded p-3 mb-2">

            <div class="d-flex justify-content-between">

                <div>

                    <strong>
                        ${x.paymentName}
                    </strong>

                    <div>
                        Rs ${x.billSummaryAmount.toFixed(2)}
                    </div>

                    ${x.remarks
                ? `<small>${x.remarks}</small>`
                : ""
            }

                </div>

                <button
                    class="btn btn-danger btn-sm remove-split-payment"
                    data-index="${index}">

                    <i class="bi bi-trash"></i>

                </button>

            </div>

        </div>`;
    });

    $(".pos-split-bill-details")
        .html(html);

    CalculateRemainingAmount();
}



// ==============================
// DELETE PAYMENT
// ==============================

$(document).on(
    "click",
    ".remove-split-payment",
    function () {

        let index =
            $(this).data("index");

        splitPaymentDetails.splice(
            index,
            1
        );

        renderPayments();
    });



// ==============================
// REMAINING AMOUNT
// ==============================

function getPaidAmount() {

    return splitPaymentDetails.reduce(

        (sum, x) =>
            sum +
            Number(
                x.billSummaryAmount || 0
            ),

        0
    );
}


function getTotalAmount() {

    let total =
        $("#pos-split-bill-modal-total")
            .text()
            .replace("Rs", "")
            .trim();

    return parseFloat(total) || 0;
}


function CalculateRemainingAmount() {

    let remaining =
        getTotalAmount()
        -
        getPaidAmount();

    if (remaining < 0)
        remaining = 0;
    $(".pos-split-add-payment-row")
        .prop("disabled", remaining <= 0)
        .toggleClass("disabled", remaining <= 0);

    $("#DisplaySplitPosRemainingBillAmount")
        .text(
            remaining.toFixed(2)
        );
}



// ==============================
// RESET
// ==============================

function resetPaymentInputs() {

    $(".payment-split-option")
        .val("");

    $(".debtor-split-provider-select")
        .html(`
            <option value="">
                Select debtor
            </option>`);

    $(".debtor-split-container")
        .hide();

    $(".epay-split-container")
        .hide();

    $(".pos-split-payment-amount")
        .val("");

    $(".payment-split-remarks")
        .val("");
}


function resetPaymentRows() {

    splitPaymentDetails = [];

    $(".pos-split-bill-details")
        .empty();

    resetPaymentInputs();

    $("#DisplaySplitPosRemainingBillAmount")
        .text("0.00");
}


function calculateSplitBillTotal() {

    let subTotal = parseFloat(
        $("#PosSplitUiSubTotalAmt")
            .text()
            .replace(/[^\d.-]/g, '')
    ) || 0;

    let discount = parseFloat(
        $(".payment-split-discount").val()
    ) || 0;

    let taxableAmount = subTotal - discount;

    if (taxableAmount < 0)
        taxableAmount = 0;

    let tax = taxableAmount * 0.13;

    let totalBillAmt = taxableAmount + tax;

    $("#pos-split-bill-subtotal")
        .text(`Rs ${subTotal.toFixed(2)}`);

    $("#pos-split-bill-discount")
        .text(`Rs ${discount.toFixed(2)}`);

    $("#pos-split-bill-tax")
        .text(`Rs ${tax.toFixed(2)}`);

    $("#pos-split-bill-modal-total")
        .text(`Rs ${totalBillAmt.toFixed(2)}`);
}