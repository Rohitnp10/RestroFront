
$("#menuSearch").on("input", function () {
    menuSearchFilter($("#menuSearch").val());
})


function menuSearchFilter(searchText, menuheaderId) {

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

        if (!header.menus || header.menus.length === 0)
            return;

        html += `
            <div class="menu-section-title">
                ${header.title} (${header.menus.length})
            </div>

            <div class="menu-grid">
        `;

        header.menus.forEach(menu => {

            const hasVariations =
                menu.variations &&
                menu.variations.length > 0;

            const hasAddons =
                menu.addons &&
                menu.addons.length > 0;

            html += `
                <div class="menu-card">
                  <div class="imageSection">
                       <img src=${menu.imagePath}/>
                    </div>
                    <div class="menu-title">
                        ${menu.name}
                    </div>
            `;

            // Menu has variation or addon
            if (hasVariations || hasAddons) {

                let minPrice = 0;
                let maxPrice = 0;

                if (hasVariations) {

                    const prices = menu.variations.map(x => Number(x.price));

                    minPrice = Math.min(...prices);
                    maxPrice = Math.max(...prices);
                }
                else {

                    // no variation -> fallback menu price
                    minPrice = Number(menu.price);
                    maxPrice = Number(menu.price);
                }

                html += `
                    <div class="tag-badge">
                        Rs ${minPrice.toFixed(2)} - Rs ${maxPrice.toFixed(2)}
                    </div>

                    <div class="customize-order-div">
                        <button
                            class="btn-add btn-variationandaddon-customize"
                            data-menuheader-id="${menu.menuHeaderId}"
                            data-id="${menu.menuId}"
                            data-name="${menu.name}"
                            data-price="${menu.price}">
                            Customize & Add New V
                        </button>
                    </div>
                `;
            }
            else {

                html += `
                    <div class="menu-price">
                        Rs ${Number(menu.price).toFixed(2)}
                    </div>

                    <div class="customize-order-div">
                        <button
                            class="btn-add btn-customize"
                            data-menuheader-id="${menu.menuHeaderId}"
                            data-id="${menu.menuId}"
                            data-name="${menu.name}"
                            data-price="${menu.price}">
                            Customize & Add New
                        </button>
                    </div>

                    <div class="addorder2Cart-div">
                        <button
                            class="btn-add add-to-cart-btn"
                            data-menuheader-id="${menu.menuHeaderId}"
                            data-id="${menu.menuId}"
                            data-name="${menu.name}"
                            data-price="${menu.price}">
                            Add To Cart
                        </button>
                    </div>
                `;
            }

            html += `
                </div>
            `;
        });

        html += `
            </div>
        `;
    });

    $("#menuContainer").html(html);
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

    var menuheaderId = $(this).data("filter-menuheader-id");

    menuSearchFilter("", menuheaderId);
});