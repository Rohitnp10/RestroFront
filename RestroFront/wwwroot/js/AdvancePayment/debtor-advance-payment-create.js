$(document).on(
    "click",
    "#btnAdvancebBillSaveBtn",
    function () {

        saveAdvanceReceipt();

    });

function saveAdvanceReceipt() {
    $('#btnAdvancebBillSaveBtn').prop('disabled', true);

    const receiptDetailsResult =
        buildAdvanceReceiptDetailsPayload();

    if (!receiptDetailsResult.isValid) {
        $('#btnAdvancebBillSaveBtn').prop('disabled', false);
        return;
    }

    if (receiptDetailsResult.details.length === 0) {

        toastr.error("Please add at least one payment.");
        $('#btnAdvancebBillSaveBtn').prop('disabled', false);

        return;
    }

    const model =
        buildAdvanceReceiptPayload(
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
        $('#btnAdvancebBillSaveBtn').prop('disabled', false);

        return;
    }

    console.log(model);

    $.ajax({

        url:
            getBaseUrl() +
            "AdvanceReceipt/Create",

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

                Toast.success(response.message);

                $("#AdvanceDebtorPaymentModal")
                    .modal("hide");

                resetadvancePaymentRows();

                setTimeout(() => {
                    window.location.href =
                        getBaseUrl() + 'Debtor/Index';
                }, 1000)
                $('#btnAdvancebBillSaveBtn').prop('disabled', false);


            }
            else {

                Toast.error(response.message);
            }
        },

        error: function () {

            Toast.error(
                "Something went wrong while saving receipt."
            );

            $('#btnAdvancebBillSaveBtn').prop('disabled', false);

        }

    });

}


function buildAdvanceReceiptPayload(
    receiptDetails
) {

    const total =
        getadvancePaidAmount();

    return {

        receiptNo:
            "AR-" + Date.now(),

        receiptDate:
            new Date().toISOString(),

        debtorId:
            Number($("#MapSelectedDebtorId").val()),

        totalAmount:
            total,

        referenceNo: "",

        remarks: "",

        userId: userData.userId,

        mode: userData.mode,

        branchId: userData.branchId,

        receiptDetails:
            receiptDetails
    };

}



function buildAdvanceReceiptDetailsPayload() {

    if (advancePaymentDetails.length === 0) {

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

            advancePaymentDetails.map(x => ({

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