$("#btnSearch").click(function () {

    let billNo = $("#BillNo").val().trim();

    if (billNo == "") {

        toastr.warning("Enter Bill No");
        return;
    }

    loadOrdersDetailByBillNo(billNo);

});


$("#BillNo").keypress(function (e) {

    if (e.which == 13) {

        $("#btnSearch").click();

    }

});



function loadOrdersDetailByBillNo(BillNo) {

    ajaxGet({

        url: getBaseUrl() + 'SalesReturn/GetOrdersDetailByBillNo?BillNo=' + BillNo,

        success: function (res) {

            // if (res.success) {
            //     $("#BillId").val(res.billId);
            //     $("#OrdersId").val(res.ordersId);
            //     renderOrders(res.data);

            // }
            // else {

            //     $("#ordersCard").hide();

            //     toastr.error(res.message);

            // }
            if (res.redirect) {

                window.location.href = res.url;

                return;
            }

            if (res.success) {

                $("#BillId").val(res.billId);

                $("#OrdersId").val(res.ordersId);

                $("#PanNo").val(res.billInfo.panNo);

                renderOrders(res.data);

            }
            else {

                toastr.error(res.message);

            }

        },

        error: function () {

            toastr.error("Failed to load data");

        }

    });

}



function renderOrders(data) {

    let html = "";

    data.forEach(function (item) {

        html += `

        <tr>

            <td class="text-center">

                <input
                    type="checkbox"
                    class="form-check-input returnCheck">

            </td>

            <td>${item.tokenNo}</td>

            <td>

                <strong>${item.menuName}</strong>

                <br>

                <small class="text-muted">

                    ${item.statusName}

                </small>

            </td>

            <td>

                ${item.quantity}

            </td>

            <td>

                Rs ${item.unitPrice.toFixed(2)}

            </td>

            <td>

                <input

                    type="number"

                    class="form-control qty-box returnQty"

                    value="0"

                    min="0"

                    max="${item.quantity}"

                    data-price="${item.unitPrice}"

                    data-ordersdetailid="${item.ordersDetailId}"

                    data-menuid="${item.menuId}"

                    data-max="${item.quantity}">

            </td>

            <td>

                <span class="amount">

                    0.00

                </span>

            </td>

        </tr>

        `;

    });

    $("#tblOrdersBody").html(html);

    $("#ordersCard").show();

}



$(document).on("input", ".returnQty", function () {

    let qty = parseInt($(this).val()) || 0;

    let max = parseInt($(this).data("max"));

    let price = parseFloat($(this).data("price"));

    if (qty > max) {

        qty = max;

        $(this).val(max);
        Toast.Error(`Max Quantity Allowed is ${qty}`);
    }

    if (qty < 0) {

        qty = 0;

        $(this).val(0);

    }

    $(this)

        .closest("tr")

        .find(".amount")

        .text((qty * price).toFixed(2));

});


$(document).on("change", ".returnCheck", function () {

    $("#selectedCount").text(

        $(".returnCheck:checked").length

    );

});