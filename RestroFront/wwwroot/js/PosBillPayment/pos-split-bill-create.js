$("#btnPosSplitPaymentSave").click(function () {

    $('#btnPosSplitPaymentSave').prop('disabled', true);

    // ============================
    // 1. Validate Payment Details
    // ============================

    let billDetailResult = buildBillDetailsPayload();



    if (!billDetailResult.isValid) {
        return;
    }



    // ============================
    // 2. Build Split Items
    // ============================

    let items = [];


    $(".split-row").each(function () {


        let row = $(this);


        if (!row.find(".split-checkbox").prop("checked"))
            return;



        let orderDetailId =
            parseInt(row.data("orderdetailid"));


        let qty =
            parseInt(
                row.find(".split-qty").val()
            ) || 0;


        let unitPrice =
            parseFloat(
                row.data("unitprice")
            ) || 0;



        items.push({

            ordersDetailId: orderDetailId,

            quantity: qty,

            unitPrice: unitPrice

        });


    });




    if (items.length === 0) {
        toastr.warning(
            "Please select item to split"
        );
        $('#btnPosSplitPaymentSave').prop('disabled', false);

        return;
    }





    // ============================
    // 3. Build Bill
    // ============================


    let billPayload =
        buildBillPayload(
            billDetailResult.details
        );




    // ============================
    // 4. Final DTO
    // ============================


    let payload = {


        parentOrderId:
            parseInt(
                $("#POSOrderId").val()
            ),


        tableId:
            parseInt(
                $("#POSTableNo").val()
            ),

        userId: userData.userId,

        branchId: userData.branchId,

        mode: userData.mode,


        bill:

            billPayload,




        items: items

    };




    console.log(
        "FINAL PAYLOAD",
        payload
    );




    $.ajax({

        url:
            getBaseUrl() +
            "PayBillandSplitOrder",


        type: "POST",


        contentType: "application/json",


        data:
            JSON.stringify(payload),



        success: function (res) {


            if (res.success) {

                Toast.success(
                    "Bill Paid and Order Split Successfully"
                );

                $('#btnPosSplitPaymentSave').prop('disabled', false);

                location.reload();

            }
            else {

                Toast.error(
                    res.message
                );
                $('#btnPosSplitPaymentSave').prop('disabled', false);

            }


        },


        error: function (xhr) {

            console.log(xhr.responseText);

            toastr.error(
                "Payment failed"
            );
            $('#btnPosSplitPaymentSave').prop('disabled', false);

        }

    });


});




function buildBillPayload(billDetails) {

    const subTotal =
        parseMoney(
            "#pos-split-bill-subtotal"
        );

    const discount =
        parseMoney(
            "#pos-split-bill-discount"
        );

    const tax =
        parseMoney(
            "#pos-split-bill-tax"
        );

    const total =
        parseMoney(
            "#pos-split-bill-modal-total"
        );

    return {

        ordersId:
            Number(
                $("#MapPosSplitPopupOrderId")
                    .val()
            ),

        billNo:
            "BILL-" + Date.now(),

        billAlias:
            "POS",

        billDate:
            new Date().toISOString(),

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
            $("#PosCustomerName").val(),
        address:
            $("#PosCustomerAddress").val(),
        contactNo:
            $("#PosCustomerContact").val(),
        panNo:
            $("#PosCustomerPano").val(),

        nepaliDate:
            new Date().toISOString(),

        billDetails:
            billDetails
    };
}


function buildBillDetailsPayload() {

    if (splitPaymentDetails.length === 0) {

        toastr.error("Please add payment.");
        $('#btnPosSplitPaymentSave').prop('disabled', false);
        return {
            isValid: false,
            details: []
        };
    }

    let totalPaid = splitPaymentDetails.reduce(

        (sum, x) =>
            sum +
            Number(x.billSummaryAmount || 0),

        0
    );

    let billTotal = getTotalAmount();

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

        details: splitPaymentDetails.map(x => ({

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

        }))
    };
}

function parseMoney(selector) {
    return Number($(selector).text().replace(/[^\d.-]/g, "")) || 0;
}