let updateCart = [];



function calculateUnitPrice(item) {
    let price = 0;

    if (item.variation) {
        price += Number(item.variation.price) || 0;
    } else {
        price += Number(item.basePrice || 0);
    }

    (item.addons || []).forEach(x => {
        price += Number(x.price) || 0;
    });

    (item.toppings || []).forEach(x => {
        price += Number(x.price) || 0;
    });

    return price;
}

updateCart = existingOrderDetails.map(detail => {
    const variationRows = existingVariations.filter(x => x.OrdersDetailId === detail.OrdersDetailId);
    const addonRows = existingAddons.filter(x => x.OrdersDetailId === detail.OrdersDetailId);
    const toppingRows = existingToppings.filter(x => x.OrdersDetailId === detail.OrdersDetailId);

    const variation = variationRows.length > 0
        ? {
            menuVariationId: variationRows[0].MenuVariationId,
            name: variationRows[0].MenuVariationName,
            price: Number(variationRows[0].VariationPrice)
        }
        : null;

    const addons = addonRows.map(x => ({
        menuAddonId: x.MenuAddonId,
        name: x.MenuAddonName,
        price: Number(x.AddonPrice)
    }));

    const toppings = toppingRows.map(x => ({
        menuToppingId: x.MenuToppingId,
        name: x.ToppingName,
        price: Number(x.ToppingPrice)
    }));

    const lineKey = createLineKey(
        detail.MenuId,
        variation ? variation.menuVariationId : null,
        addons.map(x => x.menuAddonId),
        toppings.map(x => x.menuToppingId),
        detail.Remarks || ""
    );

    return {
        lineKey,
        ordersDetailId: detail.OrdersDetailId,
        menuId: detail.MenuId,
        name: detail.MenuName,
        basePrice: variation ? 0 : Number(detail.UnitPrice),
        unitPrice: Number(detail.UnitPrice),
        quantity: detail.Quantity,
        remarks: detail.Remarks || "",
        variation,
        addons,
        toppings,
        isExisting: true,
        isDeleted: false
    };
});


// 🔥 Display Customize Card and Render Data
$(document).on("click", ".btn-customize", function () {
    $("#emptyCart").hide();
    $(".cart-header").hide();

    const menuid = $(this).data("id"); //MenuId
    const menuHeaderId = $(this).data("menuheader-id");
    const menuName = $(this).data("name");
    const price = parseFloat($(this).data("price"));

    $(".customize-item-title").text(menuName);
    $(".customize-price-badge").text('Rs ' + price);
    $(".customize-bottom-price").text('Rs ' + price);

    loadMenuHeaderById(menuHeaderId, price, menuName, menuid);

    // Set data attributes for Add to Cart button in Customize Card
    $("#addToCartBtn")
        .attr("data-id", menuid)
        .attr("data-name", menuName)
        .attr("data-price", price);

});



//Add to Cart
$(document).on("click", ".add-to-cart-btn", function () {
    const menuId = Number($(this).data("id"));
    const name = $(this).data("name");
    const price = Number($(this).data("price"));
    var remarks = $("#customize-remarks").val();

    const lineKey = createLineKey(menuId, null, [], [], "");

    const existingNewItem = updateCart.find(x =>
        x.lineKey === lineKey &&
        x.ordersDetailId === 0 &&
        !x.isDeleted
    );

    let customizequantity;
    if (!existingNewItem) {
        customizequantity = parseInt($("#customize-menu-qty").val());
    }

    if (existingNewItem) {
        existingNewItem.quantity += 1;
        existingNewItem.remarks = remarks ?? ""
    } else {
        updateCart.push({
            lineKey,
            ordersDetailId: 0,
            menuId,
            name,
            basePrice: price,
            unitPrice: (isMenuVatInclusive ? price / 1.13 : price).toFixed(2),
            quantity: customizequantity > 0 ? customizequantity : 1,
            remarks: remarks ?? "",
            variation: null,
            addons: [],
            toppings: [],
            isExisting: false,
            isDeleted: false
        });
    }

    renderCart();

    $(".cart-header").show();
    $(".custom-card").hide();//Hide Customize Card
});




// 🔥 INCREMENT QTY
// $(document).on("click", ".increase-qty", function () {
//     const lineKey = $(this).data("line-key");
//     const item = updateCart.find(x => x.lineKey === lineKey);

//     if (!item) return;

//     item.quantity += 1;
//     renderCart();
// });
$(document).on("click", ".increase-qty", function () {

    const lineKey = $(this).data("line-key");

    const item = updateCart.find(x =>
        x.lineKey === lineKey &&
        x.ordersDetailId === 0 &&
        !x.isDeleted
    );

    if (!item) return;

    item.quantity += 1;

    renderCart();
});



// 🔥 DECREMENT QTY
// $(document).on("click", ".decrease-qty", function () {
//     const lineKey = $(this).data("line-key");
//     const item = updateCart.find(x => x.lineKey === lineKey);

//     if (!item) return;

//     item.quantity -= 1;

//     if (item.quantity <= 0) {
//         if (item.ordersDetailId > 0) {
//             item.isDeleted = true;
//         } else {
//             updateCart = updateCart.filter(x => x.lineKey !== lineKey);
//         }
//     }

//     renderCart();
// });

$(document).on("click", ".decrease-qty", function () {

    const lineKey = $(this).data("line-key");

    const item = updateCart.find(x =>
        x.lineKey === lineKey &&
        x.ordersDetailId === 0 &&
        !x.isDeleted
    );

    if (!item) return;


    item.quantity--;


    if (item.quantity <= 0) {
        updateCart = updateCart.filter(x => {

            const isTargetItem =
                x.lineKey === lineKey &&
                x.ordersDetailId === 0;

            return !isTargetItem;
        });
    }


    renderCart();
});



// 🔥 REMOVE ITEM
// $(document).on("click", ".remove-cart-item", function () {
//     const lineKey = $(this).data("line-key");
//     const item = updateCart.find(x => x.lineKey === lineKey);

//     if (!item) return;

//     if (item.ordersDetailId > 0) {
//         item.isDeleted = true;
//     } else {
//         updateCart = updateCart.filter(x => x.lineKey !== lineKey);
//     }

//     renderCart();
// });

$(document).on("click", ".remove-cart-item", function () {

    const lineKey = $(this).data("line-key");


    const item = updateCart.find(x =>
        x.lineKey === lineKey &&
        x.ordersDetailId === 0 &&
        !x.isDeleted
    );


    if (!item) return;


    updateCart = updateCart.filter(x => {

        const isTargetItem =
            x.lineKey === lineKey &&
            x.ordersDetailId === 0;

        return !isTargetItem;
    });


    renderCart();
});


//Render Cart

function renderCart() {
    let html = "";
    let total = 0;
    let itemTotal = 0;


    const activeItems = updateCart.filter(x => !x.isDeleted);

    if (activeItems.length === 0) {
        $("#cartItems").html(`<div class="text-center text-muted py-3">No items</div>`);
        CalculateTotalAmount();
        return;
    }

    activeItems.forEach(item => {
        const lineTotal = item.unitPrice * item.quantity;

        const isNewItem = item.ordersDetailId === 0;
        if (isNewItem && item.variation != null && isMenuVatInclusive) {
            total += lineTotal / 1.13;
            itemTotal = lineTotal ;
        } else {
            total += lineTotal;
            itemTotal = lineTotal;
        }

        let optionsHtml = "";

        if (item.variation) {
            optionsHtml += `<span class="option-badge variation">${item.variation.name} (+Rs ${(isMenuVatInclusive && isNewItem ? item.variation.price / 1.13 : item.variation.price).toFixed(2) })</span>`;
        }

        item.addons.forEach(x => {
            optionsHtml += `<span class="option-badge addon">${x.name} (+Rs ${(isMenuVatInclusive && isNewItem ? x.price / 1.13 : x.price).toFixed(2) })</span>`;
        });

        item.toppings.forEach(x => {
            optionsHtml += `<span class="option-badge topping">${x.name} (+Rs ${(isMenuVatInclusive && isNewItem ? x.price / 1.13 : x.price).toFixed(2) })</span>`;
        });

        html += `
            <div class="cart-item">
                <div class="cart-item-header">
                    <div class="menu-name">${item.name}</div>
                    <div class="item-total">Rs ${(isMenuVatInclusive ? itemTotal : lineTotal).toFixed(2)}</div>
                </div>

                <div class="option-group">
                    ${optionsHtml}
                </div>

                <div class="cart-footer">
                    ${isNewItem ? `
                        <button class="decrease-qty btn btn-sm btn-secondary"
                                data-line-key="${item.lineKey}">
                            -
                        </button>
                    ` : ""}

                    <span>Qty: ${item.quantity}</span>

                    ${isNewItem ? `
                        <button class="increase-qty btn btn-sm btn-primary"
                                data-line-key="${item.lineKey}">
                            +
                        </button>

                        <button class="remove-cart-item btn btn-sm btn-danger"
                                data-line-key="${item.lineKey}">
                            x
                        </button>
                    ` : ""}

                    <span>Unit Price: Rs ${(isMenuVatInclusive  ? item.unitPrice / 1 : item.unitPrice).toFixed(2) }</span>
                </div>
                 <div class="remark-section">
                    <b>${item.remarks || ""}</b>
                </div>
            </div>
        `;
    });

    $("#cartItems").html(html);
    CalculateTotalAmount();
}

function updateMenuCardButton(id, quantity) {

    // const item = updateCart.find(x =>
    //     x.MenuId == id && x.OrdersDetailId === 0
    // );
    const item = updateCart.find(x =>
        x.menuId == id &&
        x.ordersDetailId === 0
    );

    if (!item) return;

    const container = $(`#addorder2Cart-div-${id}`);

    container.html(`
        <div class="qty-box">

            <button class="qty-btn decrease-qty" data-id="${id}">-</button>

            <input class="qty-input" value="${quantity}" readonly />

            <button class="qty-btn increase-qty" data-id="${id}">+</button>

        </div>
    `);
}

// function CalculateTotalAmount() {
//     let total = 0;

//     updateCart
//         .filter(x => !x.isDeleted && x.status !== 3 && x.status !== 4)
//         .forEach(item => {
//             total += item.unitPrice * item.quantity;
//         });

//     const discount = Number($("#orderedDiscount").text()) || 0;
//     const totalAfterDiscount = Math.max(total - discount, 0);
//     const tax = Number((0.13 * totalAfterDiscount).toFixed(2));
//     const grandTotal = Number((totalAfterDiscount + tax).toFixed(2));

//     $("#subTotal").text(total.toFixed(2));
//     $("#totalAfterDiscount").text(totalAfterDiscount.toFixed(2));
//     $("#serviceCharge").text(tax.toFixed(2));
//     $("#grandTotal").text(grandTotal.toFixed(2));
// }

function CalculateTotalAmount() {
    let total = 0;

    updateCart
        .filter(x => !x.isDeleted && x.status !== 3 && x.status !== 4)
        .forEach(item => {
            total += item.unitPrice * item.quantity;
        });

    //If IsVat true than 13%
    if (isVat) {

        if (isMenuVatInclusive) {

            const subTotal = total ;
            const discount = Number(
                $("#orderedDiscount")
                    .text()
                    .replace(/rs\s*/i, "")
                    .replace(/,/g, "")
                    .trim()
            ) || 0;
            const taxable = Math.max(subTotal - discount, 0);
            const tax = Number((0.13 * taxable).toFixed(2));
            const grandTotal = Number((taxable + tax).toFixed(2));

            $("#subTotal").text(subTotal.toFixed(2));
            $("#totalAfterDiscount").text(taxable.toFixed(2));
            $("#serviceCharge").text(tax.toFixed(2));
            $("#grandTotal").text(grandTotal.toFixed(2));

        } else {
            const discount = Number(
                $("#orderedDiscount")
                    .text()
                    .replace(/rs\s*/i, "")
                    .replace(/,/g, "")
                    .trim()
            ) || 0;
            const totalAfterDiscount = Math.max(total - discount, 0);
            const tax = Number((0.13 * totalAfterDiscount).toFixed(2));
            const grandTotal = Number((totalAfterDiscount + tax).toFixed(2));

            $("#subTotal").text(total.toFixed(2));
            $("#totalAfterDiscount").text(totalAfterDiscount.toFixed(2));
            $("#serviceCharge").text(tax.toFixed(2));
            $("#grandTotal").text(grandTotal.toFixed(2));
        }

    } else {
        const discount = Number(
            $("#orderedDiscount")
                .text()
                .replace(/rs\s*/i, "")
                .replace(/,/g, "")
                .trim()
        ) || 0;
        const totalAfterDiscount = Math.max(total - discount, 0);
        const tax = Number(0);
        const grandTotal = Number((totalAfterDiscount + tax).toFixed(2));

        $("#subTotal").text(total.toFixed(2));
        $("#totalAfterDiscount").text(totalAfterDiscount.toFixed(2));
        $("#serviceCharge").text(tax.toFixed(2));
        $("#grandTotal").text(grandTotal.toFixed(2));
    }


}




function resetMenuButton(id, name, price) {

    const buttonContainer = $(`#addorder2Cart-div-${id}`);

    buttonContainer.html(`
        <button class="btn-add add-to-cart-btn"
                id="cart-btn-${id}"
                data-id="${id}"
                data-name="${name}"
                data-price="${price}">
            Add to Cart
        </button>
    `);
}


//GetMenuHeader from Ajax Call

function loadMenuHeaderById(id, price, menuName, menuid) {

    ajaxGet({
        url: getBaseUrl() + 'MenuHeader/getMenuHeaderById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                let html = `

                <div class="custom-card">

                    <!-- Header Segment -->
                    <div class="card-header-orange">

                        <div class="header-title-area">

                            <i class="fa-solid fa-cart-shopping"></i>

                            <div>

                                <h5 class="menu-item-header">
                                    ${data.title}
                                </h5>

                                <p>
                                    Customize your order.
                                </p>

                            </div>

                        </div>

                        <button class="btn-close-white close-customize-card">
                            <i class="fa-solid fa-xmark"></i>
                        </button>

                    </div>

                    <!-- Body Information Segment -->
                    <div class="card-body-content">

                        <div class="row align-items-center g-0 mb-3">

                            <div class="col-4 pe-2">

                                <img src="https://menu.miracleyard.com/food-img-mero-menu.png"
                                     alt="${menuName}"
                                     class="item-image">

                            </div>

                            <div class="col-5">

                                <h6 class="customize-item-title">
                                    ${menuName}
                                </h6>

                                <small class="text-muted">
                                    ${data.description ?? ''}
                                </small>

                            </div>

                            <div class="col-3 text-end">

                                <span class="customize-price-badge">
                                    Rs ${price.toFixed(2)}
                                </span>

                            </div>

                        </div>

                        <hr class="text-muted my-3">

                        <div class="mb-2">

                            <label class="instruction-label">
                                Special Instruction / Remarks
                            </label>

                            <textarea class="form-control instruction-textarea"
                                      id="customize-remarks"
                                      rows="2"></textarea>

                            <div class="textarea-footer">

                                <span>
                                    eg: More spicy / No sugar
                                </span>

                                <span class="remarks-count">
                                    0 / 250
                                </span>

                            </div>

                        </div>

                    </div>

                    <!-- Footer -->
                    <div class="card-actions-area">

                        <div class="row align-items-center mb-3">

                            <div class="col-6">

                                <span class="customize-bottom-price">
                                    Rs ${price.toFixed(2)}
                                </span>

                            </div>

                            <div class="col-6 d-flex justify-content-end">

                                <div class="quantity-counter">

                                    <button type="button"
                                            class="menu-qty-decrease">
                                        <i class="fa-solid fa-minus"></i>
                                    </button>

                                    <input type="text"
                                           value="1"
                                           min="1"
                                           id="customize-menu-qty"
                                           readonly>

                                    <button type="button"
                                            class="menu-qty-increase">
                                        <i class="fa-solid fa-plus"></i>
                                    </button>

                                </div>

                            </div>

                        </div>

                        <div class="row g-2">

                            <div class="col-4">

                                <button class="btn btn-custom-close w-100 rounded-1 close-customize-card">

                                    <i class="fa-solid fa-xmark me-1"></i>

                                    Close

                                </button>

                            </div>

                            <div class="col-8">

                                <button id='addToCartBtn' class="btn btn-custom-cart w-100 rounded-1 add-to-cart-btn"
                                        data-id="${menuid}"
                                        data-name="${menuName}"
                                        data-price=${price.toFixed(2)}
                                        >

                                    <i class="fa-solid fa-cart-plus"></i>

                                    Add To Cart

                                    <i class="fa-solid fa-cart-plus"></i>

                                </button>

                            </div>

                        </div>

                    </div>

                </div>
                `;

                $('.customize-menu-card').html(html);

            } else {

                toastr.error(res.message);
            }
        },

        error: function () {

            toastr.error("Failed to load data");
        }
    });
}




// 🔥 INCREMENT CUSTOMIZE QTY
$(document).on("click", ".menu-qty-increase", function () {
    var currentQty = parseInt($("#customize-menu-qty").val()) || 0;
    currentQty += 1;

    var price = $(".customize-price-badge").text();
    price = parseFloat(price.replace(/rs/i, "").trim());

    var totalPrice = parseFloat(price) * parseFloat(currentQty);
    $(".customize-bottom-price").text('Rs ' + totalPrice.toFixed(2));

    $("#customize-menu-qty").val(currentQty);

});

// 🔥 DECREMENT CUSTOMIZE QTY
$(document).on("click", ".menu-qty-decrease", function () {

    var currentQty = parseInt($("#customize-menu-qty").val()) || 0;
    if (currentQty <= 1) {
        return;
    }
    currentQty -= 1;

    var price = $(".customize-price-badge").text();
    price = parseFloat(price.replace(/rs/i, "").trim());

    var totalPrice = parseFloat(price) * parseFloat(currentQty);
    $(".customize-bottom-price").text('Rs ' + totalPrice.toFixed(2));

    $("#customize-menu-qty").val(currentQty);
});


$(document).on("click", ".close-customize-card", function () {
    $(".custom-card").hide();
    $(".cart-header").show();
    $("#emptyCart").show();
})
