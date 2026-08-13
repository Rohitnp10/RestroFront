$("#btnSaveReturn").click(function () {
    $('#btnSaveReturn').prop('disabled', true);

    let details = [];

    let total = 0;

    $("#tblOrdersBody tr").each(function () {

        let checkbox = $(this).find(".returnCheck");

        if (!checkbox.is(":checked"))
            return;

        let qtyInput = $(this).find(".returnQty");

        let qty = parseInt(qtyInput.val()) || 0;

        if (qty <= 0)
            return;

        let amount = qty * parseFloat(qtyInput.data("price"));

        total += amount;

        details.push({
            SalesReturnDetailId: 0,
            SalesReturnId:0,
            OrdersDetailId: qtyInput.data("ordersdetailid"),
            MenuId: qtyInput.data("menuid"),
            ReturnQuantity: qty,
            ReturnDetailAmount: amount,
            userId: userData.userId,
            branchId: userData.branchId,
            mode: userData.mode
        });

    });

    let model = {

        BillId: parseInt($("#BillId").val()),

        OrdersId: parseInt($("#OrdersId").val()),

        SalesReturnDate: $("#ReturnDate").val(),

        remarks: $("#Remarks").val(),

        ReturnTotalAmount: total,

        SalesReturnDetail: details,

        panNo: $("#PanNo").val()

    };

    if (model.panNo == "" || model.panNo == null) {
        Toast.error("Pan No is required For SalesReturn");
        $('#btnSaveReturn').prop('disabled', false);

        return;
    }

    if (details.length === 0) {

        toastr.warning("Please select at least one item.");
        $('#btnSaveReturn').prop('disabled', false);

        return;

    }


    console.log(model);

    $.ajax({

        url:
            getBaseUrl() +
            "SalesReturn/Create",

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

                toastr.success(
                    response.message
                );

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() +
                        "SalesReturn/Index";

                }, 1000);
                $('#btnSaveReturn').prop('disabled', false);

            }
            else {

                toastr.error(
                    response.message
                );
                $('#btnSaveReturn').prop('disabled', false);

            }
        },

        error: function () {

            toastr.error(
                "Something went wrong while creating SalesReturn."
            );
            $('#btnSaveReturn').prop('disabled', false);

        }
    });
});