$("#btnUpdateReturn").click(function () {
    $('#btnUpdateReturn').prop('disabled', true);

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

            SalesReturnDetailId: parseInt(qtyInput.data("salesreturndetailid")),

            SalesReturnId: parseInt($("#SalesReturnId").val()),

            OrdersDetailId: parseInt(qtyInput.data("ordersdetailid")),

            MenuId: parseInt(qtyInput.data("menuid")),

            ReturnQuantity: qty,

            ReturnDetailAmount: amount,

            userId: userData.userId,

            branchId: userData.branchId,
            mode: userData.mode

        });

    });

    if (details.length === 0) {

        toastr.warning("Please select at least one item.");

        return;

    }

    let model = {

        SalesReturnId: parseInt($("#SalesReturnId").val()),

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


    console.log(model);

    $.ajax({

        url: getBaseUrl() + "SalesReturn/Update",

        type: "POST",

        contentType: "application/json",

        data: JSON.stringify(model),

        headers: {

            "RequestVerificationToken":
                $('input[name="__RequestVerificationToken"]').val()

        },

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(function () {

                    window.location.href =
                        getBaseUrl() + "SalesReturn";

                }, 1000);
                $('#btnUpdateReturn').prop('disabled', false);


            }
            else {

                toastr.error(response.message);
                $('#btnUpdateReturn').prop('disabled', false);

            }

        },

        error: function (xhr) {

            if (xhr.responseJSON?.message) {

                toastr.error(xhr.responseJSON.message);
                $('#btnUpdateReturn').prop('disabled', false);

            }
            else {

                toastr.error("Something went wrong while updating Sales Return.");
                $('#btnUpdateReturn').prop('disabled', false);

            }

        }

    });

});