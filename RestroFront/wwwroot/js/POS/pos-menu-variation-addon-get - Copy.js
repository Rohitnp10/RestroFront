
let drawerDraftItem = null;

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

// posUpdateCart = existingOrderDetails.map(detail => {
//     const variationRows = existingVariations.filter(x => x.OrdersDetailId === detail.OrdersDetailId);
//     const addonRows = existingAddons.filter(x => x.OrdersDetailId === detail.OrdersDetailId);
//     const toppingRows = existingToppings.filter(x => x.OrdersDetailId === detail.OrdersDetailId);

//     const variation = variationRows.length > 0
//         ? {
//             menuVariationId: variationRows[0].MenuVariationId,
//             name: variationRows[0].MenuVariationName,
//             price: Number(variationRows[0].VariationPrice)
//         }
//         : null;

//     const addons = addonRows.map(x => ({
//         menuAddonId: x.MenuAddonId,
//         name: x.MenuAddonName,
//         price: Number(x.AddonPrice)
//     }));

//     const toppings = toppingRows.map(x => ({
//         menuToppingId: x.MenuToppingId,
//         name: x.ToppingName,
//         price: Number(x.ToppingPrice)
//     }));

//     const lineKey = createLineKey(
//         detail.MenuId,
//         variation ? variation.menuVariationId : null,
//         addons.map(x => x.menuAddonId),
//         toppings.map(x => x.menuToppingId),
//         detail.Remarks || ""
//     );

//     return {
//         lineKey,
//         ordersDetailId: detail.OrdersDetailId,
//         menuId: detail.MenuId,
//         name: detail.MenuName,
//         basePrice: variation ? 0 : Number(detail.UnitPrice),
//         unitPrice: Number(detail.UnitPrice),
//         quantity: detail.Quantity,
//         remarks: detail.Remarks || "",
//         variation,
//         addons,
//         toppings,
//         isExisting: true,
//         isDeleted: false
//     };
// });
if (existingOrderDetails != null && existingOrderDetails.length > 0) {
    posUpdateCart = mapOrderDataToCart(
        existingOrderDetails,
        existingVariations,
        existingAddons,
        existingToppings
    );
}


$(document).on('click', '.pos-btn-variationandaddon-customize', function () {
    var menuId = $(this).data("id");
    var menuName = $(this).data("name");
    loadPosVariationsandAddonsOrderById(menuId, menuName)
})
async function loadPosVariationsandAddonsOrderById(menuId, menuName) {

    ajaxGet({
        url: getBaseUrl() + 'GetVariationsandAddons?MenuId=' + menuId,

        success: async function (res) {

            if (res.success) {

                const data = res.data;

                const isExists = await CheckIfPOSToppingsExists(menuId);

                console.log(isExists);

                renderMenuDrawer(data, menuId, menuName, isExists);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}



//CheckIfVariationsExists
function CheckIfPOSToppingsExists(menuId) {
    return new Promise((resolve, reject) => {

        ajaxGet({
            url: getBaseUrl() + 'CheckIfVariationsExists?MenuId=' + menuId,

            success: function (res) {

                if (res.success) {
                    resolve(res.data);
                } else {
                    toastr.error(res.message);
                    resolve(false);
                }
            },

            error: function () {
                toastr.error("Failed to load data");
                reject("Failed to load data");
            }
        });

    });
}

// function loadOrderById(menuId, menuName) {

//     ajaxGet({
//         url: getBaseUrl() + 'GetVariationsandAddons?MenuId=' + menuId,

//         success: function (res) {

//             if (res.success) {

//                 const data = res.data;
//                 renderMenuDrawer(res.data, menuId, menuName);

//             } else {
//                 toastr.error(res.message);
//             }
//         },

//         error: function () {
//             toastr.error("Failed to load data");
//         }
//     });
// }









function renderMenuDrawer(data, menuId, menuName, isExists) {

    drawerDraftItem = {
        menuId,
        menuName,
        variation: null,
        addons: [],
        toppings: [],
        quantity: 1,
        remarks: ""
    };

    // Variation Min / Max Price
    let prices = data.variations.map(x => x.price);

    let minPrice = prices.length > 0
        ? Math.min(...prices)
        : 0;

    let maxPrice = prices.length > 0
        ? Math.max(...prices)
        : 0;

    // =========================
    // Variations


    // <input type="radio"
    //     name="variation"
    //     value="${v.menuVariationId}"
    //     ${v.isDefault ? 'checked' : ''}
    //     class="form-check-input" />
    // =========================
    const variationInputType = isExists ? "radio" : "checkbox";
    const variationInputName = isExists ? 'name="variation"' : "";

    let variationsHtml = '';

    if (data.variations && data.variations.length > 0) {

        data.variations.forEach(v => {

            variationsHtml += `
                <div class="option-item">

                    <div>

                      <input type="${variationInputType}"
${variationInputName}
data-menu-variation-id="${v.menuVariationId}"
data-menu-id="${v.menuId}"
data-name="${v.name}"
data-price="${v.price}"
value="${v.menuVariationId}"
class="form-check-input filterMenuToppings variation-radio" />

                        ${v.name}

                    </div>

                    <div class="price">
                        Rs ${Number(v.price).toFixed(2)}
                    </div>

                </div>
            `;
        });
    }

    // =========================
    // Addons
    // =========================

    let addonsHtml = '';

    if (data.addons && data.addons.length > 0) {

        data.addons.forEach(addon => {

            addonsHtml += `
                <div class="option-item">

                    <div>

                        <input type="checkbox"
       class="form-check-input addon-checkbox"
       data-menu-addon-id="${addon.menuAddonId}"
       data-name="${addon.name}"
       data-price="${addon.price}" />

                        ${addon.name}

                    </div>

                    <div class="price">
                        Rs ${Number(addon.price).toFixed(2)}
                    </div>

                </div>
            `;
        });
    }

    const html = `

<div class="offcanvas offcanvas-end menu-detail-drawer"
     tabindex="-1"
     id="menuDetailDrawer">

    <div class="drawer-header">

        <div class="d-flex align-items-center gap-2">

            <button class="btn btn-link p-0"
                    data-bs-dismiss="offcanvas">

                <i class="fa-solid fa-chevron-left"></i>

            </button>

            <div>

                <h5 class="mb-0 cart-drawer-top-header">
                    ${menuName}
                </h5>

                <small>
                    Customize your order
                </small>

            </div>

        </div>

        <button class="btn-close"
                data-bs-dismiss="offcanvas">
        </button>

    </div>

    <div class="offcanvas-body p-0">

        <div class="product-info">

            <div class="row align-items-center">

                <div class="col">

                    <h6 class="fw-bold text-orange mb-1">
                        ${menuName}
                    </h6>

                    <small class="text-muted">
                        Select variation and addons
                    </small>

                </div>

                <div class="col-auto">

                    <span class="price-chip">
                        Rs ${minPrice.toFixed(2)}
                        -
                        Rs ${maxPrice.toFixed(2)}
                    </span>

                </div>

            </div>

        </div>

        ${data.variations.length > 0 ? `
        <div class="section-block">

            <h5 class="section-title">

                Variations

                <span class="required-text">
                 ${isExists ? "(Choose one)" : "(Choose one or more)"}
                </span>

            </h5>

            ${variationsHtml}

        </div>
        ` : ''}

        ${data.addons.length > 0 ? `
        <div class="section-block">

            <h5 class="section-title">

                Addons

                <span class="addon-rule">
                    (Optional)
                </span>

            </h5>

            ${addonsHtml}

        </div>
        ` : ''}

        <div class="section-block">

            <label class="form-label">
                Special Instructions / Remarks
            </label>

            <textarea class="form-control"
                      rows="3"
                      placeholder="More spicy, no onion, less cheese">
            </textarea>

        </div>

    </div>

    <div class="section-block mapped-toppings-section d-none">
       <h5 class="section-title">
          Selected Variation Toppings
       </h5>

       <div class="mapped-toppings-container">
          <!-- dynamic content here -->
       </div>
   </div>

    <div class="drawer-footer">

        <div class="footer-top">

            <div class="final-price">
                Rs <span id='posvariationaddontopping-final-price'>${minPrice.toFixed(2)} <span/> 
            </div>

            <div class="qty-box">

                <button class="qty-btn drawer-pos-qty-minus">
                    -
                </button>

                <span class="pos-qty-value">
                    1
                </span>

                <button class="qty-btn drawer-pos-qty-plus">
                    +
                </button>

            </div>

        </div>

        <div class="row g-2 mt-2">

            <div class="col-4">

                <button class="btn btn-danger w-100"
                        data-bs-dismiss="offcanvas">
                    Close
                </button>

            </div>

            <div class="col-8">

               <button class="btn btn-orange w-100 btn-variationandaddon-add"
                data-menu-id="${menuId}"
                data-id="${menuId}"
                data-menu-name="${menuName}"
                data-name="${menuName}">
                Add To Cart
               </button>

            </div>

        </div>

    </div>

</div>
`;

    $('#menuDrawerContainer').html(html);

    const offcanvasElement =
        document.getElementById('menuDetailDrawer');

    const drawer =
        bootstrap.Offcanvas.getOrCreateInstance(offcanvasElement);

    drawer.show();
}


//Menu Drawer Quantity Increment
$(document).on("click", ".drawer-pos-qty-plus", function () {
    let qty = Number($(".pos-qty-value").text()) || 1;
    qty++;
    $(".pos-qty-value").text(qty);

    drawerDraftItem.quantity = qty;
    updateDrawerFinalPrice();
});

//Menu Drawser Quantity Decrement

$(document).on("click", ".drawer-pos-qty-minus", function () {
    let qty = Number($(".pos-qty-value").text()) || 1;
    if (qty <= 1) return;

    qty--;
    $(".pos-qty-value").text(qty);

    drawerDraftItem.quantity = qty;
    updateDrawerFinalPrice();
});




//add-to-cart Normal with no variations
$(document).on("click", ".pos-btn-add-cart", function () {

    const menuId = Number($(this).data("id"));
    const menuName = $(this).data("name");

    const menuCard = $(this).closest(".menu-card");

    let priceText = menuCard.find(".menu-price").text();

    let price = parseFloat(
        priceText.replace("Rs", "").trim()
    ) || 0;



     price =
        isMenuVatInclusive
         ? Number((price / 1.13).toFixed(2))
         : price;


    const lineKey = createLineKey(
        menuId,
        null,
        [],
        [],
        ""
    );

    const existingItem = posUpdateCart.find(
        x =>
            x.lineKey === lineKey &&
            x.ordersDetailId === 0 &&
            !x.isDeleted
    );

    if (existingItem) {

        existingItem.quantity += 1;

    } else {

        posUpdateCart.push({
            lineKey,
            ordersDetailId: 0,
            menuId,
            name: menuName,
            basePrice: price,
            unitPrice: price,
            quantity: 1,
            remarks: "",

            variation: null,
            addons: [],
            toppings: [],

            isExisting: false,
            isDeleted: false
        });
    }

    updaterenderCart();
});



//add-2-cart with variations,addons,toppings
$(document).on(
    "click",
    ".btn-variationandaddon-add",
    function () {

        const menuId = Number($(this).data("menu-id"));

        const menuName = $(this).data("menu-name");

        const selectedVariations = $(".variation-radio:checked");

        if (
            $(".variation-radio").length > 0 &&
            selectedVariations.length === 0
        ) {
            toastr.error("Please select a variation");
            return;
        }

        let addons = [];

        $(".addon-checkbox:checked").each(function () {

            addons.push({
                menuAddonId: Number($(this).data("menu-addon-id")),
                name: $(this).data("name"),
                price: Number($(this).data("price"))
            });

        });

        let toppings = [];

        $(".topping-checkbox:checked").each(function () {

            toppings.push({
                menuToppingId: Number($(this).data("menu-topping-id")),
                name: $(this).data("name"),
                price: Number($(this).data("price"))
            });

        });

        const qty = Number($(".pos-qty-value").text()) || 1;

        const remarks =
            $(".offcanvas-body textarea")
                .val()
                ?.trim() || "";

        selectedVariations.each(function () {

            const variation = {
                menuVariationId: Number($(this).data("menu-variation-id")),
                name: $(this).data("name"),
                price: Number($(this).data("price"))
            };

            const currentToppings =
                $(this).attr("type") === "checkbox"
                    ? []
                    : toppings;

            const lineKey = createLineKey(
                menuId,
                variation.menuVariationId,
                addons.map(x => x.menuAddonId),
                currentToppings.map(x => x.menuToppingId),
                remarks
            );

            const item = {

                lineKey,

                ordersDetailId: 0,

                menuId,

                name: menuName,

                basePrice: 0,

                quantity: qty,

                remarks,

                variation,

                addons,

                toppings: currentToppings,

                isExisting: false,

                isDeleted: false

            };

            item.unitPrice = calculateUnitPrice(item);


            item.unitPrice =
                isMenuVatInclusive
                ? Number((item.unitPrice / 1.13).toFixed(2))
                : item.unitPrice;


            const existingItem =
                posUpdateCart.find(
                    x =>
                        x.lineKey === lineKey &&
                        x.ordersDetailId === 0 &&
                        !x.isDeleted
                );

            if (existingItem) {

                existingItem.quantity += qty;

            }
            else {

                posUpdateCart.push(item);

            }

        });

        updaterenderCart();

        const drawer =
            bootstrap.Offcanvas.getInstance(
                document.getElementById("menuDetailDrawer")
            );

        if (drawer)
            drawer.hide();

    }
);




//Render Cart
function updaterenderCart() {

    let html = "";
    let total = 0;
    let itemTotal = 0;


    const activeItems = posUpdateCart.filter(x => !x.isDeleted);

    if (activeItems.length === 0) {

        $(".current-order-detail").html(
            `<tr><td colspan="4" class="text-center text-muted py-3">No items</td></tr>`
        );

        CalculateUpdateTotalAmount();
        return;
    }

    activeItems.forEach(item => {

        const lineTotal = item.unitPrice * item.quantity;
        const isNewItem = item.ordersDetailId === 0;
        if (isNewItem && item.variation != null && isMenuVatInclusive) {
            total += lineTotal / 1.13;
            itemTotal = lineTotal;
        } else {
            total += lineTotal;
            itemTotal = lineTotal;
        }

        let optionsHtml = "";

        if (item.variation) {
            optionsHtml += `
                <div class="text-primary ms-3">
                    Variation: ${item.variation.name}
                </div>`;
        }

        item.addons.forEach(x => {
            optionsHtml += `
                <div class="text-success ms-3">
                    Addon: ${x.name}
                </div>`;
        });

        item.toppings.forEach(x => {
            optionsHtml += `
                <div class="text-warning ms-3">
                    Topping: ${x.name}
                </div>`;
        });

        html += `
            <tr class="pos-order-row-details" data-order-detail-id=${item.ordersDetailId}>

                <td>
                    <input type="checkbox" class="orders-items" />
                </td>

                <td>
                    <strong>${item.name}</strong>
                    ${optionsHtml}
                    <div style="color:#7f7f7f;">UnitPrice: ${item.unitPrice}</div>
                    <div style="color:#7f7f7f;">Qty: ${item.quantity}</div>
                </td>

               <td>
    <div class="qty-box">

        ${item.ordersDetailId === 0 ? `
            <button class="pos-qty-minus" data-line-key="${item.lineKey}">-</button>
        ` : ''}

        <span>${item.quantity}</span>

        ${item.ordersDetailId === 0 ? `
            <button class="pos-qty-plus" data-line-key="${item.lineKey}">+</button>
        ` : ''}

        ${item.ordersDetailId === 0 ? `
            <button class="remove-item text-danger" data-line-key="${item.lineKey}">
                x
            </button>
        ` : ''}

    </div>
</td>

                <td>Rs ${(isMenuVatInclusive ? itemTotal : lineTotal).toFixed(2)}</td>

            </tr>
        `;
    });

    $(".current-order-detail").html(html);

    CalculateUpdateTotalAmount();
    checkIfCartToCartIsAppended();
}

// function CalculateUpdateTotalAmount() {
//     let total = 0;

//     posUpdateCart
//         .filter(x => !x.isDeleted)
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

// function CalculateUpdateTotalAmount() {

//     let subtotal = 0;

//     posUpdateCart
//         .filter(x => !x.isDeleted && x.status !== 3 && x.status !== 4)
//         .forEach(item => {
//             subtotal += item.unitPrice * item.quantity;
//         });

//     // Remove all non-numeric characters except decimal point
//     const discount = Number($("#POSOrdersDiscountAmount").text().replace(/[^0-9.]/g, "")) || 0;

//     const taxable = Math.max(subtotal - discount, 0);

//     const tax = Number((taxable * 0.13).toFixed(2));

//     const grandTotal = Number((taxable + tax).toFixed(2));

//     $("#POSOrdersNetAmount").text("Rs " + subtotal.toFixed(2));
//     $("#POSOrdersDiscountAmount").text("Rs " + discount.toFixed(2));
//     $("#POSOrdersTaxableAmount").text("Rs " + taxable.toFixed(2));
//     $("#POSOrdersTaxAmount").text("Rs " + tax.toFixed(2));
//     $("#POSOrdersTotalAmount").text("Rs " + grandTotal.toFixed(2));
// }

function CalculateUpdateTotalAmount() {
    let total = 0;

    posUpdateCart
        .filter(x => !x.isDeleted && x.status !== 3 && x.status !== 4)
        .forEach(item => {
            total += item.unitPrice * item.quantity;
        });

    //If IsVat true than 13%
    if (isVat) {

        if (isMenuVatInclusive) {

            const subTotal = total ;
            const discount = Number($("#POSOrdersDiscountAmount").text().replace(/[^0-9.]/g, "")) || 0;
            const taxable = Math.max(subTotal - discount, 0);
            const tax = Number((0.13 * taxable).toFixed(2));
            const grandTotal = Number((taxable + tax).toFixed(2));

            $("#POSOrdersNetAmount").text("Rs " + subTotal.toFixed(2));
            $("#POSOrdersDiscountAmount").text("Rs " + discount.toFixed(2));
            $("#POSOrdersTaxableAmount").text("Rs " + taxable.toFixed(2));
            $("#POSOrdersTaxAmount").text("Rs " + tax.toFixed(2));
            $("#POSOrdersTotalAmount").text("Rs " + grandTotal.toFixed(2));

        } else {
            const discount = Number($("#POSOrdersDiscountAmount").text().replace(/[^0-9.]/g, "")) || 0;
            const totalAfterDiscount = Math.max(total - discount, 0);
            const tax = Number((0.13 * totalAfterDiscount).toFixed(2));
            const grandTotal = Number((totalAfterDiscount + tax).toFixed(2));

            $("#POSOrdersNetAmount").text("Rs " + total.toFixed(2));
            $("#POSOrdersDiscountAmount").text("Rs " + discount.toFixed(2));
            $("#POSOrdersTaxableAmount").text("Rs " + taxable.toFixed(2));
            $("#POSOrdersTaxAmount").text("Rs " + tax.toFixed(2));
            $("#POSOrdersTotalAmount").text("Rs " + grandTotal.toFixed(2));
        }

    } else {
        const discount = Number($("#POSOrdersDiscountAmount").text().replace(/[^0-9.]/g, "")) || 0;
        const totalAfterDiscount = Math.max(total - discount, 0);
        const tax = Number(0);
        const grandTotal = Number((totalAfterDiscount + tax).toFixed(2));

        $("#POSOrdersNetAmount").text("Rs " + total.toFixed(2));
        $("#POSOrdersDiscountAmount").text("Rs " + discount.toFixed(2));
        $("#POSOrdersTaxableAmount").text("Rs " + taxable.toFixed(2));
        $("#POSOrdersTaxAmount").text("Rs " + tax.toFixed(2));
        $("#POSOrdersTotalAmount").text("Rs " + grandTotal.toFixed(2));
    }


}




$(document).on("change", ".filterMenuToppings", function () {

    updateDrawerFinalPrice();

    if ($(this).attr("type") !== "radio")
        return;

    $(".mapped-toppings-container").html("");

    $(".mapped-toppings-section")
        .addClass("d-none");

    if ($(this).is(":checked")) {

        loadMappedToppingByMenuId(

            $(this).data("menu-id"),

            $(this).data("menu-variation-id")

        );

    }

});

$(document).on("change", ".variation-radio, .addon-checkbox, .topping-checkbox", function () {
    updateDrawerFinalPrice();
});

$(document).on("click", ".pos-qty-plus", function () {

    const lineKey = $(this).data("line-key");

    const item = posUpdateCart.find(x =>
        x.lineKey === lineKey &&
        x.ordersDetailId === 0 &&
        !x.isDeleted
    );

    if (!item) return;

    // ONLY NEW ITEMS
    if (item.ordersDetailId !== 0) return;

    item.quantity += 1;

    updaterenderCart();
    CalculateUpdateTotalAmount();

});


$(document).on("click", ".pos-qty-minus", function () {

    const lineKey = $(this).data("line-key");

    const item = posUpdateCart.find(x =>
        x.lineKey === lineKey &&
        x.ordersDetailId === 0 &&
        !x.isDeleted
    );

    if (!item) return;

    // ONLY NEW ITEMS
    if (item.ordersDetailId !== 0) return;

    item.quantity -= 1;

    if (item.quantity <= 0) {
        // posUpdateCart = posUpdateCart.filter(x =>
        //     x.lineKey !== lineKey
        // );
        posUpdateCart = posUpdateCart.filter(x => {

            const isTargetItem =
                x.lineKey === lineKey &&
                x.ordersDetailId === 0;

            return !isTargetItem;
        });
    }

    updaterenderCart();
    CalculateUpdateTotalAmount();

});

$(document).on("click", ".remove-item", function () {

    const lineKey = $(this).data("line-key");

    const item = posUpdateCart.find(x =>
        x.lineKey === lineKey &&
        !x.isDeleted
    );

    if (!item) return;

    // ONLY NEW ITEMS
    if (item.ordersDetailId !== 0) return;

    posUpdateCart = posUpdateCart.filter(x =>
        x.lineKey !== lineKey
    );

    updaterenderCart();
    CalculateUpdateTotalAmount();

});


function updateDrawerFinalPrice() {

    const qty = Number($(".pos-qty-value").text()) || 1;

    const selectedVariations = $(".variation-radio:checked");
    const variationType = $(".variation-radio").first().attr("type");

    let totalPrice = 0;

    // -------------------------
    // RADIO MODE
    // -------------------------
    if (variationType === "radio") {

        let unitPrice = 0;

        selectedVariations.each(function () {
            unitPrice += Number($(this).data("price")) || 0;
        });

        $(".addon-checkbox:checked").each(function () {
            unitPrice += Number($(this).data("price")) || 0;
        });

        $(".topping-checkbox:checked").each(function () {
            unitPrice += Number($(this).data("price")) || 0;
        });

        totalPrice = unitPrice * qty;

        if (drawerDraftItem) {
            drawerDraftItem.unitPrice = unitPrice;
            drawerDraftItem.quantity = qty;
        }
    }

    // -------------------------
    // CHECKBOX MODE
    // -------------------------
    else {

        let addonTotal = 0;

        $(".addon-checkbox:checked").each(function () {
            addonTotal += Number($(this).data("price")) || 0;
        });

        selectedVariations.each(function () {

            const variationPrice =
                Number($(this).data("price")) || 0;

            totalPrice += (variationPrice + addonTotal);

        });

        totalPrice *= qty;

        if (drawerDraftItem) {
            drawerDraftItem.unitPrice = totalPrice / qty;
            drawerDraftItem.quantity = qty;
        }
    }

    $("#posvariationaddontopping-final-price")
        .text(totalPrice.toFixed(2));
}


function loadMappedToppingByMenuId(id, variationId) {

    ajaxGet({
        url: getBaseUrl() + 'GetMenuMappedToppingsByMenuandVariationId?MenuId=' + id + '&VariationId=' + variationId,

        success: function (res) {

            if (res.success) {

                let html = '';

                if (res.data && res.data.mappedToppingMenus.length > 0) {

                    res.data.mappedToppingMenus.forEach(x => {

                        html += `
                            <div class="option-item">
                                <div>
                                   <input type="checkbox"
       class="form-check-input topping-checkbox"
       data-menu-topping-id="${x.menuToppingId}"
       data-name="${x.name}"
       data-price="${x.price}" />

                                    ${x.name}
                                </div>

                                <div class="price">
                                    Rs ${Number(x.price).toFixed(2)}
                                </div>
                            </div>
                        `;
                    });

                    $(".mapped-toppings-container").html(html);
                    $(".mapped-toppings-section").removeClass("d-none");

                } else {
                    $(".mapped-toppings-container").html('');
                    $(".mapped-toppings-section").addClass("d-none");
                }

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}



//
function checkIfCartToCartIsAppended() {
    if ($('.pos-order-row-details[data-order-detail-id="0"]').length > 0) {
        $("#update-pos-order-items").show();
        $(".pay-btn").hide();
        $(".add-btn").hide();
    } else {
        $("#update-pos-order-items").hide();
        $(".pay-btn").show();
        $(".add-btn").show();
    }
}