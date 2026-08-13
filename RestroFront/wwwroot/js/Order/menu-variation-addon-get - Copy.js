
$(document).on('click', '.btn-variationandaddon-customize', function () {
    var menuId = $(this).data("id");
    var menuName = $(this).data("name");
    loadOrderById(menuId, menuName)
})

async function loadOrderById(menuId, menuName) {

    ajaxGet({
        url: getBaseUrl() + 'GetVariationsandAddons?MenuId=' + menuId,

        success: async function (res) {

            if (res.success) {

                const data = res.data;

                const isExists = await CheckIfToppingsExists(menuId);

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
function CheckIfToppingsExists(menuId) {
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






function renderMenuDrawer(data, menuId, menuName, isExists) {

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
       class="form-check-input filterMenuToppings variation-radio"/>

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
                Rs <span id='variationaddontopping-final-price'>${minPrice.toFixed(2)} <span/> 
            </div>

            <div class="qty-box">

                <button class="qty-btn qty-minus">
                    -
                </button>

                <span class="qty-value">
                    1
                </span>

                <button class="qty-btn qty-plus">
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

               <button class="btn btn-orange w-100 add-variation-addon-to-cart"
                data-menu-id="${menuId}"
                data-menu-name="${menuName}">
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


// $(document).on("click", ".add-variation-addon-to-cart", function () {
//     const menuId = Number($(this).data("menu-id"));
//     const menuName = $(this).data("menu-name");


//     // One iteration for radio
//     // Multiple iterations for checkbox

//     selectedVariations.each(function () {

//         const currentVariation = {
//             menuVariationId: Number($(this).data("menu-variation-id")),
//             name: $(this).data("name"),
//             price: Number($(this).data("price"))
//         };

//         const lineKey = createLineKey(
//             menuId,
//             currentVariation.menuVariationId,
//             addons.map(x => x.menuAddonId),
//             toppings.map(x => x.menuToppingId),
//             remarks
//         );

//         const item = {
//             lineKey: lineKey,
//             menuId: menuId,
//             name: menuName,
//             basePrice: 0,
//             quantity: qty,
//             remarks: remarks,
//             variation: currentVariation,
//             addons: addons,
//             toppings: toppings
//         };

//         item.unitPrice = calculateUnitPrice(item);

//         const existingItem = cart.find(x => x.lineKey === lineKey);

//         if (existingItem) {
//             existingItem.quantity += qty;
//         }
//         else {
//             cart.push(item);
//         }

//     });

//     // Refresh cart only once
//     renderCart();

//     // Close drawer
//     const drawerElement = document.getElementById("menuDetailDrawer");
//     const drawer = bootstrap.Offcanvas.getInstance(drawerElement);

//     if (drawer)
//         drawer.hide();
// });

$(document).on("click", ".add-variation-addon-to-cart", function () {

    const menuId = Number($(this).data("menu-id"));
    const menuName = $(this).data("menu-name");

    // Get all selected variations
    const selectedVariations = $(".variation-radio:checked");

    // Validation
    if ($(".variation-radio").length > 0 && selectedVariations.length === 0) {
        toastr.error("Please select a variation");
        return;
    }

    // Get selected addons
    let addons = [];

    $(".addon-checkbox:checked").each(function () {

        addons.push({
            menuAddonId: Number($(this).data("menu-addon-id")),
            name: $(this).data("name"),
            price: Number($(this).data("price"))
        });

    });

    // Get selected toppings
    let toppings = [];

    $(".topping-checkbox:checked").each(function () {

        toppings.push({
            menuToppingId: Number($(this).data("menu-topping-id")),
            name: $(this).data("name"),
            price: Number($(this).data("price"))
        });

    });

    // Quantity
    const qty = Number($(".qty-value").text()) || 1;

    // Remarks
    const remarks = $(".offcanvas-body textarea").val() || "";

    // Radio -> loop once
    // Checkbox -> loop many times
    selectedVariations.each(function () {

        const currentVariation = {
            menuVariationId: Number($(this).data("menu-variation-id")),
            name: $(this).data("name"),
            price: Number($(this).data("price"))
        };

        // If variation is checkbox then toppings should not be used
        const currentToppings =
            $(this).attr("type") === "checkbox"
                ? []
                : toppings;

        const lineKey = createLineKey(
            menuId,
            currentVariation.menuVariationId,
            addons.map(x => x.menuAddonId),
            currentToppings.map(x => x.menuToppingId),
            remarks
        );

        const item = {
            lineKey,
            menuId,
            name: menuName,
            basePrice: 0,
            quantity: qty,
            remarks,
            variation: currentVariation,
            addons,
            toppings: currentToppings
        };

        item.unitPrice = calculateUnitPrice(item);

        const existingItem = cart.find(x => x.lineKey === lineKey);

        if (existingItem) {
            existingItem.quantity += qty;
        }
        else {
            cart.push(item);
        }

    });

    renderCart();

    const drawerElement = document.getElementById("menuDetailDrawer");

    const drawer = bootstrap.Offcanvas.getInstance(drawerElement);

    if (drawer)
        drawer.hide();

});


// $(document).on('change', '.filterMenuToppings', function () {

//     if ($(this).is(':checked')) {

//         var menuId = $(this).data('menu-mapped-id');
//         var variationId = $(this).data('menu-variation-id');

//         loadMappedToppingByMenuId(menuId, variationId);

//         console.log(menuId);
//         console.log(variationId);
//     }
//     //Unchecked then remove from ui
//     $(".mapped-toppings-container").html('');
//     $(".mapped-toppings-section").addClass("d-none");
// });

// $(document).on('change', '.filterMenuToppings', function () {
//     $(".mapped-toppings-container").html('');
//     $(".mapped-toppings-section").addClass("d-none");

//     if ($(this).is(':checked')) {
//         var menuId = $(this).data('menu-id');
//         var variationId = $(this).data('menu-variation-id');

//         loadMappedToppingByMenuId(menuId, variationId);
//     }

//     updateDrawerFinalPrice();
// });

$(document).on("change", ".filterMenuToppings", function () {

    // Always update price
    updateDrawerFinalPrice();

    // If variation is checkbox, no toppings should load
    if ($(this).attr("type") !== "radio")
        return;

    $(".mapped-toppings-container").html("");
    $(".mapped-toppings-section").addClass("d-none");

    if ($(this).is(":checked")) {

        PosOrderCreateloadMappedToppingByMenuId(
            $(this).data("menu-id"),
            $(this).data("menu-variation-id")
        );
    }
});

$(document).on("change", ".variation-radio, .addon-checkbox, .topping-checkbox", function () {
    updateDrawerFinalPrice();
});

$(document).on("click", ".qty-plus", function () {
    let qty = Number($(".qty-value").text()) || 1;
    $(".qty-value").text(qty + 1);
    updateDrawerFinalPrice();
});

$(document).on("click", ".qty-minus", function () {
    let qty = Number($(".qty-value").text()) || 1;
    if (qty <= 1) return;

    $(".qty-value").text(qty - 1);
    updateDrawerFinalPrice();
});

function updateDrawerFinalPrice() {

    const qty = Number($(".qty-value").text()) || 1;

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
    }

    // -------------------------
    // CHECKBOX MODE
    // -------------------------
    else {

        // Total addon price
        let addonTotal = 0;

        $(".addon-checkbox:checked").each(function () {
            addonTotal += Number($(this).data("price")) || 0;
        });

        // Each selected variation becomes a separate cart item
        selectedVariations.each(function () {

            let variationPrice = Number($(this).data("price")) || 0;

            totalPrice += (variationPrice + addonTotal);

        });

        totalPrice *= qty;
    }

    $("#variationaddontopping-final-price")
        .text(totalPrice.toFixed(2));
}


function PosOrderCreateloadMappedToppingByMenuId(id, variationId) {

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