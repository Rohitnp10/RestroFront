
let currentMenuToppingMappings = [];


$(document).on('click', '[data-bs-target="#mapMenuandtoppingModal"]', function () {

    let menuId = $(this).data('menu-id');
    let variationId = $(this).data('variation-id');
    $('#MapPopupMenuId').val(menuId);
    $('#MapPopupVariationId').val(variationId);
    loadMappedToppingByMenuId(menuId,variationId);

});





function loadMappedToppingByMenuId(id,variationId) {

    ajaxGet({
        url: getBaseUrl() + 'GetMenuMappedToppingsByMenuandVariationId?MenuId=' + id + '&VariationId=' + variationId,

        success: function (res) {

            if (res.success) {

                renderMenuToppings(res.data);


            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

function renderMenuToppings(data) {

    const mappedToppings = data.mappedToppingMenus || [];

    // Assign mapped ids
    mappedToppings.forEach(x => {
        currentMenuToppingMappings.push(x.menuToppingMappingId);
    });

    let html = `
        <div class="row g-3">
    `;

    data.menuToppingDtos.forEach(topping => {

        // Find matching mapped topping
        let mappedTopping = mappedToppings.find(
            x => x.menuToppingId === topping.menuToppingId
        );

        let isChecked = mappedTopping ? "checked" : "";

        let menuToppingMappingId =
            mappedTopping?.menuToppingMappingId || 0;

        html += `
            <div class="col-md-4 col-sm-6">

                <div class="card topping-card shadow-sm border-0">

                    <div class="card-body py-2 px-3">

                        <div class="form-check d-flex align-items-center">

                            <input class="form-check-input topping-checkbox me-2"
                                   type="checkbox"
                                   value="${topping.menuToppingId}"
                                   data-menu-topping-mapping-id="${menuToppingMappingId}"
                                   id="Topping_${topping.menuToppingId}"
                                   ${isChecked}>

                            <label class="form-check-label w-100"
                                   for="Topping_${topping.menuToppingId}">

                                <div class="d-flex justify-content-between">

                                    <span>
                                        ${topping.name}
                                    </span>

                                    <span class="text-success fw-bold">
                                        Rs ${parseFloat(topping.price).toFixed(2)}
                                    </span>

                                </div>

                            </label>

                        </div>

                    </div>

                </div>

            </div>
        `;
    });

    html += `</div>`;

    $(".mapandUnmappedtoppingLists").html(html);
}

let addonsData = [];


$(document).on("click", ".listtoppings", function () {

    ajaxGet({
        url: getBaseUrl() + "getAllToppings",
        success: function (res) {

            renderDrawer(
                "Toppings List",
                res.data.items || [],
                "topping"
            );
        }
    });

});



function loadToppingById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetToppingById?ToppingId=' + id,

        success: function (res) {

            if (res.success) {
                const data = res.data;
                $("#UpdateMenuToppingId").val(data.menuToppingId);
                $("#UpdateToppingName").val(data.name);
                $("#UpdateToppingPrice").val(data.price);


            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

