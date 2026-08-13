
$(document).ready(() => {
    InitalPaymentModalLoad();
})







$(document).on("click", ".add-payment-row", function () {

    let row = $(this).closest(".bill-detail-item");

    let clone = row.clone();
    let inputValue = parseFloat(clone.find("input").val()) || 0;
    if (inputValue === 0) {
        toastr.error("Input value cannot be 0");
        return;
    }
    // reset values
    clone.find("select").val("");
    clone.find("input").val("");

    clone.find(".creditor-container").hide();

    // Clear creditor dropdown
    clone.find(".creditor-provider-select").html(
        '<option value="">Select Creditor</option>'
    );

    $(".bill-detail-items").prepend(clone);

    CalculateRemainingAmount();
});


$(document).on("click", ".remove-payment-row", function () {

    if ($(".bill-detail-item").length === 1) {
        return; // keep at least one row
    }

    $(this).closest(".bill-detail-item").remove();

    CalculateRemainingAmount();
});


//Check if it is Duplicate
function isDuplicateProvider(value, currentRow) {

    let duplicate = false;

    $(".payment-option").each(function () {

        if (this !== currentRow && $(this).val() === value && value !== "") {
            duplicate = true;
        }
    });

    return duplicate;
}


//Blocking Duplicate Selection
$(document).on("change", ".payment-option", function () {

    let val = $(this).val();
    let text = $(this).find(":selected").text();

    const currentRow = $(this).closest(".bill-detail-item");

    if (text.toLowerCase() === "creditors") {

        loadCreditor(currentRow);

    } else {

        currentRow.find(".creditor-container").hide();
        currentRow.find(".creditor-provider-select").empty();
    }

    if (isDuplicateProvider(val, this)) {

        alert("This payment provider is already selected!");
        $(this).val("");
        return;
    }

    CalculateRemainingAmount();
});



function CalculateRemainingAmount() {

    let total = getTotalAmount();

    let paid = 0;

    $(".payment-amount").each(function () {

        let val = parseFloat($(this).val()) || 0;
        paid += val;
        if (paid > total) {
            alert("Payment Amount cannot be greater than total amount");
            return;
        }
    });

    let remaining = total - paid;

    if (remaining < 0) remaining = 0;

    $("#DisplayRemainingBillAmount").text(remaining.toFixed(2));
}

$(document).on("input", ".payment-amount", function () {
    CalculateRemainingAmount();
});







//Gives total Amount
function getTotalAmount() {

    let totalValue = $("#modal-total").text() || "0";
    return parseFloat(totalValue.replace("Rs", "").trim()) || 0;
}


//Initial payment Load
function InitalPaymentModalLoad() {

    let totalAmt = getTotalAmount();

    $(".payment-amount").first().val(totalAmt.toFixed(2));

    CalculateRemainingAmount();
}



function loadCreditor(row) {

    ajaxGet({
        url: getBaseUrl() + 'GetAllDebtors',

        success: function (res) {

            if (res.success) {

                loadSelectCreditors(
                    row,
                    res.data.items
                );

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load creditors");
        }
    });
}

// function loadSelectCreditors(row, data) {

//     let optionsHtml =
//         `<option value="">Select Creditor</option>`;

//     data.forEach(x => {

//         optionsHtml += `
//             <option value="${x.debtorsId}">
//                 ${x.name}
//             </option>
//         `;
//     });

//     row.find(".creditor-provider-select")
//         .html(optionsHtml);

//     row.find(".creditor-container")
//         .show();
// }

function loadSelectCreditors(row, data) {
    const creditors = Array.isArray(data) ? data : (data.items || []);

    let optionsHtml = `<option value="">Select Creditor</option>`;

    creditors.forEach(x => {
        optionsHtml += `
            <option value="${x.debtorId}">
                ${x.name}
            </option>
        `;
    });

    row.find(".creditor-provider-select").html(optionsHtml);
    row.find(".creditor-container").show();
}