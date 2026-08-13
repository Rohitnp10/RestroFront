$(document).on(
    "click",
    "#btnReceivablebBillSaveBtn",
    function () {

        saveReceivableReceipt();

    });

function saveReceivableReceipt() {
    $('#btnReceivablebBillSaveBtn').prop('disabled', true);

    const receiptDetailsResult =
        buildReceivableReceiptDetailsPayload();

    if (!receiptDetailsResult.isValid) {
        return;
    }

    if (receiptDetailsResult.details.length === 0) {

        toastr.error("Please add at least one payment.");

        return;
    }

    const model =
        buildReceivableReceiptPayload(
            receiptDetailsResult.details
        );

    const paidAmount =
        receiptDetailsResult.details.reduce(

            (sum, x) =>
                sum + Number(x.amount || 0),

            0
        );

    if (
        Number(paidAmount.toFixed(2))
        !==
        Number(model.totalAmount.toFixed(2))
    ) {

        toastr.error(
            "Receipt amount mismatch."
        );

        return;
    }

    console.log(model);

    $.ajax({

        url:
            getBaseUrl() +
            "ReceivableReceipt/Create",

        type: "POST",

        contentType: "application/json",

        data: JSON.stringify(model),

        headers: {

            "RequestVerificationToken":
                $('input[name="__RequestVerificationToken"]')
                    .val()
        },

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                $("#ReceivableDebtorPaymentModal")
                    .modal("hide");

                resetReceivablePaymentRows();
                $('#btnReceivablebBillSaveBtn').prop('disabled', false);

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Debtor/Index';
                }, 1000)

            }
            else {

                toastr.error(response.message);
                $('#btnReceivablebBillSaveBtn').prop('disabled', false);

            }
        },

        error: function () {

            toastr.error(
                "Something went wrong while saving receipt."
            );
            $('#btnReceivablebBillSaveBtn').prop('disabled', false);

        }

    });

}


function buildReceivableReceiptPayload(
    receiptDetails
) {

    const total =
        getReceivablePaidAmount();

    return {

        receiptNo:
            "AR-" + Date.now(),

        receiptDate:
            new Date().toISOString(),

        debtorId:
            Number($("#MapSelectedReceivableDebtorId").val()),

        totalAmount:
            total,

        referenceNo: "",

        remarks: "",

        userId: userData.userId,

        branchId: userData.branchId,

        mode: userData.mode,

        receiptDetails:
            receiptDetails
    };

}



function buildReceivableReceiptDetailsPayload() {

    if (receivablePaymentDetails.length === 0) {

        toastr.error(
            "Please add payment."
        );

        return {

            isValid: false,
            details: []
        };
    }

    return {

        isValid: true,

        details:

            receivablePaymentDetails.map(x => ({

                paymentOptionsId:
                    x.paymentOptionsId,

                epayId:
                    x.epayId,

                posCardId:
                    x.posCardId,

                amount:
                    x.billSummaryAmount,

                paymentName:
                    x.paymentName

            }))
    };

}

function getReceivablePaidAmount() {

    return receivablePaymentDetails.reduce(

        (sum, x) =>
            sum +
            Number(
                x.billSummaryAmount || 0
            ),

        0
    );
}