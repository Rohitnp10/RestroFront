
$("#menuSearch").on("input", function () {
    menuSearchFilter($("#menuSearch").val());
})




// function menuSearchFilter(searchText) {

//     ajaxPostWithFile({
//         url: getBaseUrl() + 'Order/FilterMenuLists?searchText=' + searchText,

//         success: function (res) {

//             if (res.success) {

//                 let html = "";

//                 res.data.forEach(group => {

//                     html += `
//                         <div class="menu-section-title">
//                             ${group.title} (${group.items.length})
//                         </div>

//                         <div class="menu-grid">
//                     `;

//                     group.items.forEach(item => {
//                         html += `
//                             <div class="menu-card">
//                                 <div class="menu-title">${item.name}</div>
//                                 <div class="menu-price">Rs ${item.price}</div>

//                                 <button class="btn-customize">Customize & Add New</button>
//                                 <button class="btn-add add-to-cart-btn" 
//                                 data-id="${item.menuId}"
//                                 data-name="${item.name}"
//                                 data-price="${item.price}">Add to Cart</button>
//                             </div>
//                         `;
//                     });

//                     html += `</div>`;
//                 });

//                 // 🔥 THIS IS THE FIX
//                 $("#menuContainer").html(html);
//             }
//             else {
//                 toastr.error(res.message);
//             }
//         },

//         error: function () {
//             toastr.error("Failed to load data");
//         }
//     });
// }

function menuSearchFilter(searchText,menuheaderId) {

    $.ajax({
        url: '/Order/FilterMenuLists',
        type: 'GET',
        data: {
            searchText: searchText,
            menuHeaderId: menuheaderId
        },

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            let data = res.data;

            // buildCategoryPanel(data.headers);
            buildMenuPanel(data.headers);
        },

        error: function () {
            toastr.error("Failed to load menu");
        }
    });
}



function buildCategoryPanel(headers) {

    let html = `
        <div class="category-header">
            Product
        </div>
    `;

    headers.forEach(header => {

        if (!header.menus || header.menus.length === 0)
            return;

        html += `
        <div class="category-item filtermenuheader" data-filter-menuheader-id="${header.menuHeaderId}">
            ${header.title}
        </div>
    `;
    });

    $(".category-panel").html(html);
}


function buildMenuPanel(headers) {
    let html = "";

    headers.forEach(header => {
        if (!header.menus || header.menus.length === 0) return;

        html += `
            <div class="menu-section">
                <div class="menu-section-title">
                    <span>${header.title}</span>
                    <span class="section-count">(${header.menus.length})</span>
                </div>

                <div class="menu-grid">
        `;

        header.menus.forEach(menu => {
            const hasVariations = menu.variations && menu.variations.length > 0;
            const hasAddons = menu.addons && menu.addons.length > 0;
            const hasImage = menu.imagePath && String(menu.imagePath).trim() !== "";
            const hasOptions = hasVariations || hasAddons;

            let tilePriceHtml = `Rs ${Number(menu.price).toFixed(2)}`;
            if (hasOptions) {
                if (hasVariations) {
                    const prices = menu.variations.map(x => Number(x.price));
                    const minPrice = Math.min(...prices);
                    const maxPrice = Math.max(...prices);
                    tilePriceHtml = `Rs ${minPrice.toFixed(2)} <span class="range-sep">&ndash;</span> Rs ${maxPrice.toFixed(2)}`;
                } else {
                    tilePriceHtml = `Rs ${Number(menu.price).toFixed(2)}`;
                }
            }

            html += `
                <div class="menu-card">
                    <div class="tile-image${hasImage ? "" : " is-empty"}">
                        ${hasImage
                            ? `<img src="${menu.imagePath}" alt="${menu.name}" loading="lazy"
                                    onerror="this.parentNode.classList.add('is-empty');this.remove();" />`
                            : ``}

                        <div class="tile-price">${tilePriceHtml}</div>
                    </div>

                    <div class="tile-name" title="${menu.name}">${menu.name}</div>

                    ${
                        hasOptions
                            ? `
                        <div class="tile-actions tile-actions--single">
                            <button
                                class="btn-add btn-variationandaddon-customize"
                                data-menuheader-id="${menu.menuHeaderId}"
                                data-id="${menu.menuId}"
                                data-name="${menu.name}"
                                data-price="${menu.price}">
                                <i class="fa-solid fa-sliders"></i>
                                CHOOSE OPTIONS
                            </button>
                        </div>
                    `
                            : `
                        <div class="tile-actions">
                            <button
                                class="btn-note btn-customize"
                                title="Add a note for this item"
                                data-menuheader-id="${menu.menuHeaderId}"
                                data-id="${menu.menuId}"
                                data-name="${menu.name}"
                                data-price="${menu.price}">
                                <i class="fa-solid fa-pen-to-square"></i>
                                CUSTOMIZE
                            </button>

                            <div class="addorder2Cart-div"
                                 id="addorder2Cart-div-${menu.menuId}"
                                 data-menu-id="${menu.menuId}"
                                 data-name="${menu.name}"
                                 data-price="${menu.price}">
                                <button
                                    class="btn-add add-to-cart-btn"
                                    id="cart-btn-${menu.menuId}"
                                    data-id="${menu.menuId}"
                                    data-name="${menu.name}"
                                    data-price="${menu.price}">
                                    <i class="fa-solid fa-cart-plus"></i>
                                    ADD TO CART
                                </button>
                            </div>
                        </div>
                    `
                    }
                </div>
            `;
        });

        html += `
                </div>
            </div>
        `;
    });

    $("#menuContainer").html(html);

    // Keep in-cart items showing their stepper after a search/filter rebuild
    if (typeof syncMenuCardSteppers === "function") syncMenuCardSteppers();
}





function loadOrderById(id) {

    ajaxGet({
        url: getBaseUrl() + 'Order/GetById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#OrderId').val(data.OrderId);
                $('#OrderHeaderId').val(data.OrderHeaderId);
                $('#TokenTypeId').val(data.tokenTypeId);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}


//Filter Based on MenuheaderId
$(document).on('click', '.filtermenuheader', function () {

    $('.filtermenuheader').removeClass('active');
    $(this).addClass('active');

    var menuheaderId = $(this).data("filter-menuheader-id");

    menuSearchFilter("", menuheaderId);
});