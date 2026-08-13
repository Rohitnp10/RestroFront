
$(document).ready(function () {
    showCartFooter();
});

// let cart = [];

// function createLineKey(menuId, variationId, addonIds, toppingIds, remarks) {
//     return [
//         menuId,
//         variationId || "no-variation",
//         addonIds.sort().join("-") || "no-addon",
//         toppingIds.sort().join("-") || "no-topping",
//         remarks || ""
//     ].join("|");
// }

function calculateUnitPrice(item) {
    let price = 0;

    if (item.variation) {
        price += Number(item.variation.price);
    } else {
        price += Number(item.basePrice || 0);
    }

    item.addons.forEach(x => price += Number(x.price));
    item.toppings.forEach(x => price += Number(x.price));

    return price;
}


// 🔥 Display Customize Card and Render Data
$(document).on("click", ".btn-customize", function () {
    $("#emptyCart").hide();
    $(".cart-header").hide();

    const menuid = $(this).data("id"); //MenuId
    const menuHeaderId = $(this).data("menuheader-id");
    const menuName = $(this).data("name");
    const price = parseFloat($(this).data("price"));

    let displayPrice = isMenuVatInclusive ? price / 1.13 : price

    $(".customize-item-title").text(menuName);
    $(".customize-price-badge").text('Rs ' + displayPrice);
    $(".customize-bottom-price").text('Rs ' + displayPrice);

    loadMenuHeaderById(menuHeaderId, price, menuName, menuid, displayPrice);

    // Set data attributes for Add to Cart button in Customize Card
    $("#addToCartBtn")
        .attr("data-id", menuid)
        .attr("data-name", menuName)
        .attr("data-price", price);

});


// $(document).on("click", ".add-to-customize-cart-btn", function () {


//     const id = $("#addToCartBtn").attr("data-id");
//     const name = $("#addToCartBtn").attr("data-name");
//     const priceText = $(".customize-bottom-price").text();

//     const price = parseFloat(
//         priceText.replace(/rs/i, "").trim()
//     );

//     const qty = parseFloat($("#customize-menu-qty").val());
//     var remarks = $("#customize-remarks").val();
//     //Check Existing Items
//     const existingItem = cart.find(x => x.id == id);

//     if (existingItem) {
//         existingItem.quantity += 1;
//     }
//     else {

//         cart.push({
//             id: id,
//             name: name,
//             price: price,
//             quantity: qty,
//             remarks: remarks
//         });
//     }
//     // 🔥 UPDATE BUTTON
//     const item = cart.find(x => x.id == id);

//     updateMenuCardButton(id, item.quantity);

//     renderCart();
//     $(".custom-card").hide();

// });

$(document).on("click", ".add-to-cart-btn", function () {
    const menuId = Number($(this).data("id"));
    const name = $(this).data("name");
    const price = Number($(this).data("price"));
    var remarks = $("#customize-remarks").val();

    const lineKey = createLineKey(menuId, null, [], [], "");
    const existingItem = cart.find(x => x.lineKey === lineKey);

    let customizequantity;
    if (!existingItem) {
         customizequantity = parseInt($("#customize-menu-qty").val());
    }

    if (existingItem) {
        existingItem.quantity += 1;
        existingItem.remarks  = remarks ?? ""
    } else {
        cart.push({
            lineKey,
            menuId,
            name,
            basePrice: price,
            unitPrice: price,
            quantity: customizequantity > 0 ? customizequantity : 1,
            remarks: remarks ?? "",
            variation: null,
            addons: [],
            toppings: []
        });
    }

    renderCart();

    $(".cart-header").show();
    $(".custom-card").hide();//Hide Customize Card
    $("#customize-menu-qty").val(0);
});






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


// 🔥 ADD TO CART
// $(document).on("click", ".add-to-cart-btn", function () {
//     //Hide Customize Card
//     $(".custom-card").hide();


//     const id = $(this).data("id");
//     const name = $(this).data("name");
//     const price = parseFloat($(this).data("price"));

//     const existingItem = cart.find(x => x.id == id);

//     if (existingItem) {
//         existingItem.quantity += 1;
//     }
//     else {

//         cart.push({
//             id: id,
//             name: name,
//             price: price,
//             quantity: 1,
//             remarks: ""
//         });
//     }
//     // 🔥 UPDATE BUTTON
//     const item = cart.find(x => x.id == id);

//     updateMenuCardButton(id, item.quantity);

//     renderCart();
// });


// 🔥 INCREMENT QTY
// $(document).on("click", ".increase-qty", function () {

//     const id = $(this).data("id");

//     const item = cart.find(x => x.id == id);

//     if (item) {

//         item.quantity = parseFloat(item.quantity);
//         item.quantity += 1;

//         updateMenuCardButton(id, item.quantity);
//     }

//     renderCart();
//     CalculateTotalAmount();
// });


// // 🔥 DECREMENT QTY
// $(document).on("click", ".decrease-qty", function () {

//     const id = $(this).data("id");

//     const item = cart.find(x => x.id == id);

//     if (item) {
//         item.quantity = parseFloat(item.quantity);
//         item.quantity -= 1;
//         updateMenuCardButton(id, item.quantity);

//         if (item.quantity <= 0) {

//             cart = cart.filter(x => x.id != id);

//             const buttonContainer = $(`#qty-input-${id}`).closest(".addorder2Cart-div");

//             buttonContainer.html(`
//         <button class="btn-add add-to-cart-btn"
//                 id="cart-btn-${id}"
//                 data-id="${id}"
//                 data-name="${item.name}"
//                 data-price="${item.price}">
//             Add to Cart
//         </button>
//     `);
//         }
//         CalculateTotalAmount();

//     }

//     renderCart();
//     showCartFooter();
// });

// // 🔥 REMOVE ITEM
// $(document).on("click", ".remove-cart-item", function () {

//     const id = $(this).data("id");
//     const item = cart.find(x => x.id == id);

//     cart = cart.filter(x => x.id != id);

//     resetMenuButton(item.id, item.name, item.price);
//     renderCart();
//     CalculateTotalAmount();

// });

$(document).on("click", ".increase-qty", function () {
    const lineKey = $(this).data("line-key");
    const item = cart.find(x => x.lineKey === lineKey);

    if (item) item.quantity += 1;

    renderCart();
});

$(document).on("click", ".decrease-qty", function () {
    const lineKey = $(this).data("line-key");
    const item = cart.find(x => x.lineKey === lineKey);

    if (item) {
        item.quantity -= 1;

        if (item.quantity <= 0) {
            cart = cart.filter(x => x.lineKey !== lineKey);
        }
    }

    renderCart();
});

$(document).on("click", ".remove-cart-item", function () {
    const lineKey = $(this).data("line-key");

    cart = cart.filter(x => x.lineKey !== lineKey);

    renderCart();
});


// 🔥 RENDER CART
// function renderCart() {

//     let html = "";

//     let total = 0;

//     if (cart.length == 0) {

//         $("#emptyCart").show();

//         $("#cartItems").html(`
//             <div class="cart-empty text-center" id="emptyCart">
//                 <img src="https://cdn-icons-png.flaticon.com/512/2038/2038854.png"
//                      width="120" />

//                 <p><b>NO ITEMS IN CART</b></p>
//             </div>
//         `);

//         $("#subTotal").text("0.00");

//         return;
//     }

//     cart.forEach(item => {

//         const subTotal = item.price * item.quantity;

//         total += subTotal;

//         html += `
//             <div class="cart-item">

//                 <div class="d-flex justify-content-between">
//                     <div>
//                         <div class="cart-item-name">${item.name}</div>
//                         <div class="cart-item-price">
//                             Rs ${item.price}
//                         </div>
//                     </div>

//                     <div>
//                         <span class="remove-cart-item"
//                               data-id="${item.id}">
//                               Remove
//                         </span>
//                     </div>
//                 </div>

//                 <div class="qty-box">

//                     <button class="qty-btn decrease-qty"
//                             data-id="${item.id}">
//                         -
//                     </button>

//                     <input type="text"
//                            class="qty-input"
//                            value="${item.quantity}"
//                            readonly />



//                     <button class="qty-btn increase-qty"
//                             data-id="${item.id}">
//                         +
//                     </button>

//                     <strong class="cart-subtotalamount">
//                          ${subTotal.toFixed(2)}
//                     </strong>

//                 </div>
//                 <div class="remark-section">
//                   <p class='customize-remarks'><b> ${item.remarks}</b></p>
//                 </div>

//             </div>
//         `;
//     });

//     $("#cartItems").html(html);

//     $("#subTotal").text(` ${total.toFixed(2)}`);

//     CalculateTotalAmount();
//     showCartFooter();
// }

function renderCart() {
    let html = "";
    let total = 0;
    let itemTotal = 0;

    if (cart.length === 0) {
        $("#cartItems").html(`
            <div class="cart-empty text-center" id="emptyCart">
                <div class="cart-empty-icon"><i class="fa-solid fa-cart-shopping"></i></div>
                <p class="cart-empty-title">No items in cart</p>
                <p class="cart-empty-sub">Tap <b>Add</b> on a product to start the order.</p>
            </div>`);
        $("#subTotal").text("0.00");
        updateCartCount();
        syncMenuCardSteppers();
        CalculateTotalAmount();
        showCartFooter();
        return;
    }

    cart.forEach(item => {
        const subTotal = item.unitPrice * item.quantity;
        if (isMenuVatInclusive) {
            total += subTotal/1.13;
            itemTotal = subTotal / 1.13;
        } else {
            total += subTotal;
        }

        let optionsHtml = "";

        if (item.variation) {
            optionsHtml += `<div>Variation: ${item.variation.name} - Rs ${(isMenuVatInclusive ? item.variation.price / 1.13 : item.variation.price).toFixed(2)}</div>`;
        }

        if (item.addons != null && item.addons.length > 0) {
            item.addons.forEach(x => {
                optionsHtml += `<div>Addon: ${x.name} - Rs ${(isMenuVatInclusive ? x.price / 1.13 : x.price).toFixed(2)}</div>`;
            });
        }

        if (item.toppings != null && item.toppings.length > 0) {
            item.toppings.forEach(x => {
                optionsHtml += `<div>Topping: ${x.name} - Rs ${(isMenuVatInclusive ? x.price / 1.13 : x.price).toFixed(2) }</div>`;
            });
        }

        html += `
            <div class="cart-item">
                <div class="d-flex justify-content-between">
                    <div>
                        <div class="cart-item-name">${item.name}</div>
                        ${optionsHtml}
                        <div class="cart-item-price">Unit: Rs ${(isMenuVatInclusive ? item.unitPrice / 1.13 : item.unitPrice).toFixed(2) }</div>
                    </div>

                    <span class="remove-cart-item" data-line-key="${item.lineKey}">
                        Remove
                    </span>
                </div>

                <div class="qty-box">
                    <button class="qty-btn decrease-qty" data-line-key="${item.lineKey}">-</button>
                    <input type="text" class="qty-input" value="${item.quantity}" readonly />
                    <button class="qty-btn increase-qty" data-line-key="${item.lineKey}">+</button>
                    <strong>
                     Rs ${(isMenuVatInclusive ? itemTotal : subTotal).toFixed(2)}
                    </strong>
                </div>

                <div class="remark-section">
                    <b>${item.remarks || ""}</b>
                </div>
            </div>
        `;
    });

    $("#cartItems").html(html);
    $("#subTotal").text(total.toFixed(2));

    updateCartCount();
    syncMenuCardSteppers();
    CalculateTotalAmount();
    showCartFooter();
}

/* ============================================================
   In-place quantity stepper on the menu cards (simple items).
   The cart is the single source of truth; after every cart change
   renderCart() calls syncMenuCardSteppers() to reflect quantities
   back onto the product cards.
   ============================================================ */
function simpleLineKey(menuId) {
    return createLineKey(Number(menuId), null, [], [], "");
}

function cardAddButtonHtml(menuId, name, price) {
    return `
        <button class="btn-add add-to-cart-btn"
                id="cart-btn-${menuId}"
                data-id="${menuId}"
                data-name="${name}"
                data-price="${price}">
            <i class="fa-solid fa-cart-plus"></i>
            ADD TO CART
        </button>`;
}

function cardStepperHtml(menuId, quantity) {
    return `
        <div class="card-qty">
            <button class="card-qty-btn card-qty-dec" data-menu-id="${menuId}" aria-label="Decrease">
                <i class="fa-solid fa-minus"></i>
            </button>
            <span class="card-qty-value" id="card-qty-${menuId}">${quantity}</span>
            <button class="card-qty-btn card-qty-inc" data-menu-id="${menuId}" aria-label="Increase">
                <i class="fa-solid fa-plus"></i>
            </button>
        </div>`;
}

function syncMenuCardSteppers() {
    $("#menuContainer .addorder2Cart-div").each(function () {
        const $div = $(this);
        const menuId = Number($div.data("menu-id"));
        if (!menuId) return;

        const name = $div.data("name");
        const price = $div.data("price");
        const item = cart.find(x => x.lineKey === simpleLineKey(menuId));
        const qty = item ? item.quantity : 0;

        if (qty > 0) {
            // Only re-render if we're switching from Add -> stepper, otherwise
            // just update the number so we don't thrash the DOM.
            if ($div.find(".card-qty").length === 0) {
                $div.html(cardStepperHtml(menuId, qty));
            } else {
                $div.find(".card-qty-value").text(qty);
            }
        } else if ($div.find(".add-to-cart-btn").length === 0) {
            $div.html(cardAddButtonHtml(menuId, name, price));
        }
    });
}

function updateCartCount() {
    const count = cart.reduce((sum, x) => sum + Number(x.quantity), 0);
    $("#cartCount").text(count);
}

// Card stepper: increase a simple item straight from the menu card
$(document).on("click", ".card-qty-inc", function () {
    const menuId = Number($(this).data("menu-id"));
    const item = cart.find(x => x.lineKey === simpleLineKey(menuId));
    if (item) item.quantity += 1;
    renderCart();
});

// Card stepper: decrease (removes the line when it hits zero)
$(document).on("click", ".card-qty-dec", function () {
    const menuId = Number($(this).data("menu-id"));
    const lineKey = simpleLineKey(menuId);
    const item = cart.find(x => x.lineKey === lineKey);
    if (item) {
        item.quantity -= 1;
        if (item.quantity <= 0) cart = cart.filter(x => x.lineKey !== lineKey);
    }
    renderCart();
});

function updateMenuCardButton(id, quantity) {

    // 🔥 IF QTY UI ALREADY EXISTS
    if ($(`#qty-input-${id}`).length > 0) {

        $(`#qty-input-${id}`).val(quantity);

        return;
    }

    const buttonContainer = $(`#cart-btn-${id}`).parent();

    // 🔥 SHOW QTY UI FIRST TIME
    buttonContainer.html(`
        <div class="qty-box justify-content-center">

            <button class="qty-btn decrease-qty"
                    data-id="${id}">
                -
            </button>

            <input type="text"
                   id="qty-input-${id}"
                   class="qty-input"
                   value="${quantity}"
                   readonly />

            <button class="qty-btn increase-qty"
                    data-id="${id}">
                +
            </button>

        </div>
    `);
    CalculateTotalAmount();
    showCartFooter();
}

// function CalculateTotalAmount() {

//     var total = 0;

//     cart.forEach(item => {
//         total += item.price * item.quantity;
//     });

//     var tax = parseFloat((0.13 * total).toFixed(2));
//     var grandTotal = parseFloat((total + tax).toFixed(2));
//     $("#serviceCharge").text(tax.toFixed(2));
//     $("#totalAfterDiscount").text($("#subTotal").text());
//     $("#grandTotal").text(grandTotal.toFixed(2));
// }

// $("#orderedDiscount").on("change", function () {
//     var discountAmount = parseFloat($("#orderedDiscount").val()) || 0;
//     var currentSubTotalAmt = parseFloat($("#subTotal").text()) || 0;
//     var newSubTotalAmt = currentSubTotalAmt - discountAmount;
//     var serviceCharge = parseFloat((0.13 * newSubTotalAmt).toFixed(2));

//     var grandTotal = newSubTotalAmt + serviceCharge;

//     $("#subTotal").text(currentSubTotalAmt.toFixed(2))
//     $("#totalAfterDiscount").text(newSubTotalAmt.toFixed(2))

//     $("#orderedDiscount").text(discountAmount);
//     $("#serviceCharge").text(serviceCharge);
//     $("#grandTotal").text(grandTotal.toFixed(2));
// });

// function showCartFooter() {
//     if ($("#cartItems .cart-item").length > 0) {
//         $(".cart-footer").show();
//     }
//     else {
//         $(".cart-footer").hide();
//     }
// }

function CalculateTotalAmount() {
    let total = 0;

    cart.forEach(item => {
        total += item.unitPrice * item.quantity;
    });

    //If IsVat true than 13%
    if (isVat) {

        if (isMenuVatInclusive) {
            // menu rate as set on menu : menu rate/1.13 
            // sum of items (subtotal)
            // Incase of discount in % : subtotal * discount% and so on till grandtotal
            // Incase of discount in amount : Amount / 1.13 and so on till grandtotal

            const subTotal = total/1.13 ;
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

            // menu rate as set on menu
            // sum of items (subtotal)
            // Incase of discount in % : subtotal * discount% and so on till grandtotal
            // Incase of discount in amount : Amount / 1.13 and so on till grandtotal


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
        //Subtotal Discount and Grand Total ==> Subtotal-discount is Grand Total

        const discount = Number(
            $("#orderedDiscount")
                .text()
                .replace(/rs\s*/i, "")
                .replace(/,/g, "")
                .trim()
        ) || 0;
        const totalAfterDiscount = Math.max(total - discount, 0);
        const tax = Number(0); //not required if there is no VAT
        const grandTotal = Number((totalAfterDiscount + tax).toFixed(2)); // Tax not Valid on this case.

        $("#subTotal").text(total.toFixed(2));
        $("#totalAfterDiscount").text(totalAfterDiscount.toFixed(2));
        $("#serviceCharge").text(tax.toFixed(2));  // ?? Why service charge 
        $("#grandTotal").text(grandTotal.toFixed(2));
    }


}

// $("#orderedDiscount").on("change keyup", function () {
//     CalculateTotalAmount();
// });

// function CalculateTotalAmount() {
//     const systemSetting = JSON.parse(localStorage.getItem('systemSetting'));

//     // Normalize — settings may come through as boolean or string "true"/"false"
//     const isVat = toBool(systemSetting.IsVat);
//     const isMenuVatExclusive = toBool(systemSetting.IsMenuVatExclusive);

//     const VAT_RATE = 0.13;

//     let total = 0;
//     cart.forEach(item => {
//         total += item.unitPrice * item.quantity;
//     });

//     const discount = Number($("#orderedDiscount").val()) || 0;
//     const totalAfterDiscount = Math.max(total - discount, 0);

//     let subTotal = totalAfterDiscount;
//     let tax = 0;
//     let grandTotal = totalAfterDiscount;

//     if (isVat) {
//         if (isMenuVatExclusive) {
//             // Case 1: prices do NOT include VAT — add tax on top

//             const netAmount = round2(totalAfterDiscount / (1 + VAT_RATE));
//             tax = round2(totalAfterDiscount - netAmount);
//             grandTotal = totalAfterDiscount;  // total stays as-is, VAT already baked in
//             subTotal = netAmount;             // shown subtotal is the net (pre-VAT) amount
         
//         } else {
//             // Case 2: prices ALREADY include VAT — extract it, don't add it
//             tax = round2(totalAfterDiscount * VAT_RATE);
//             grandTotal = round2(totalAfterDiscount + tax);
//             subTotal = totalAfterDiscount; // unchanged, tax is extra
//         }
//     }
//     // isVat false → tax = 0, grandTotal = totalAfterDiscount, subTotal = totalAfterDiscount

//     $("#subTotal").text(subTotal.toFixed(2));
//     $("#totalAfterDiscount").text(totalAfterDiscount.toFixed(2));
//     $("#serviceCharge").text(tax.toFixed(2));
//     $("#grandTotal").text(grandTotal.toFixed(2));
// }






//Reset Menu Add to Cart Button
function resetMenuButton(id, name, price) {

    const buttonContainer = $(`#addorder2Cart-div-${id}`);

    buttonContainer.html(`
        <button class="btn-add add-to-cart-btn"
                id="cart-btn-${id}"
                data-id="${id}"
                data-name="${name}"
                data-price="${price}">
            <i class="fa-solid fa-cart-plus"></i>
            ADD TO CART
        </button>
    `);
}


//GetMenuHeader from Ajax Call

function loadMenuHeaderById(id, price, menuName, menuid, displayPrice) {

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
                                    Rs ${displayPrice.toFixed(2)}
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
                                    Rs ${displayPrice.toFixed(2)}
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



$(document).on('click', '.close-customize-card', function () {

    $('.customize-menu-card').empty();
});


function showCartFooter() {

}