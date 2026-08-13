$(document).on(
    "click",
    "#btnPosbBillSaveBtn",
    function () {

        saveBill();

    });


function saveBill() {
    $('#btnPosbBillSaveBtn').prop('disabled', true);
    const billDetailsResult =
        posbuildBillDetailsPayload();

    if (!billDetailsResult.isValid) {
        $('#btnPosbBillSaveBtn').prop('disabled', false);

        return;
    }

    if (
        billDetailsResult.details.length === 0
    ) {

        toastr.error(
            "Please add at least one payment."
        );
        $('#btnPosbBillSaveBtn').prop('disabled', false);

        return;
    }

    const model =
        posbuildBillPayload(
            billDetailsResult.details
        );

    const paidAmount =
        billDetailsResult.details.reduce(

            (sum, x) =>
                sum +
                Number(
                    x.billSummaryAmount || 0
                ),

            0
        );

    if (
        Number(paidAmount.toFixed(2))
        !==
        Number(model.totalAmount.toFixed(2))
    ) {

        toastr.error(
            "Payment amount must match bill total."
        );
        $('#btnPosbBillSaveBtn').prop('disabled', false);

        return;
    }

    console.log(model);

    $.ajax({

        url:
            getBaseUrl() +
            "Bill/Create",

        type: "POST",

        contentType:
            "application/json",

        data:
            JSON.stringify(model),

        headers: {

            "RequestVerificationToken":
                $('input[name="__RequestVerificationToken"]')
                    .val()
        },

        success: function (response) {

            if (response.success) {

              

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() +
                        "Order/POS";

                }, 1000);

            }
            else {

                Toast.error(
                    response.message
                );
                $('#btnPosbBillSaveBtn').prop('disabled', false);

            }
        },

        error: function () {

            Toast.error(
                "Something went wrong while creating bill."
            );
            $('#btnPosbBillSaveBtn').prop('disabled', false);

        }
    });
}


function posbuildBillPayload(
    billDetails
) {

    const subTotal =
        parsePosBillMoney(
            "#POSOrdersNetAmount"
        );

    const discount =
        parsePosBillMoney(
            "#POSOrdersDiscountAmount"
        );

    const tax =
        parsePosBillMoney(
            "#POSOrdersTaxAmount"
        );

    const total =
        parsePosBillMoney(
            "#POSOrdersTotalAmount"
        );

    return {

        ordersId:
            parseInt(
                $("#POSOrderId").val()
            ),

        billNo:
            "BILL-" +
            Date.now(),

        billAlias:
            "POS",

        billDate:
            new Date()
                .toISOString(),

        subTotalAmount:
            subTotal,

        discountAmount:
            discount,

        taxableAmount:
            subTotal - discount,

        vatAmount:
            tax,

        totalAmount:
            total,

        remarks: "",

        customerName:
            $("#CustomerName").val(),
        address:
            $("#CustomerAddress").val(),
        contactNo:
            $("#CustomerContact").val(),
        panNo:
            $("#CustomerPano").val(),

        nepaliDate:
            new Date()
                .toISOString(),

        userId: userData.userId,

        mode: userData.mode,

        branchId: userData.branchId,

        billDetails:
            billDetails
    };
}



function posbuildBillDetailsPayload() {

    if (
        paymentDetails.length === 0
    ) {

        toastr.error(
            "Please add payment."
        );

        return {

            isValid: false,
            details: []
        };
    }

    const totalPaid =
        paymentDetails.reduce(

            (sum, x) =>
                sum +
                Number(
                    x.billSummaryAmount || 0
                ),

            0
        );

    const billTotal =
        parsePosBillMoney(
            "#POSOrdersTotalAmount"
        );

    if (
        Number(totalPaid.toFixed(2))
        >
        Number(billTotal.toFixed(2))
    ) {

        toastr.error(
            "Payment amount cannot exceed bill total."
        );

        return {

            isValid: false,
            details: []
        };
    }

    return {

        isValid: true,

        details:
            paymentDetails.map(
                x => ({

                    paymentOptionsId:
                        x.paymentOptionsId,

                    debtorId:
                        x.debtorId,

                    epayId:
                        x.epayId,

                    posCardId:
                        x.posCardId,

                    paymentName:
                        x.paymentName,

                    billSummaryAmount:
                        x.billSummaryAmount,

                    remarks:
                        x.remarks || ""
                })
            )
    };
}


function parsePosBillMoney(
    selector
) {

    return Number(

        $(selector)
            .text()
            .replace(/[^\d.-]/g, "")

    ) || 0;
}

