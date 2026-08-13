function getBaseUrl() {

    return window.location.origin + '/';
}

function setButtonLoading(button, isLoading) {

    if (isLoading) {

        button.prop('disabled', true);

        button.find('.btn-text').text('Processing...');

        button.find('#btnLoader').removeClass('d-none');
    }
    else {

        button.prop('disabled', false);

        button.find('.btn-text').text('Save Menu');

        button.find('#btnLoader').addClass('d-none');
    }
}

function handleAjaxError(xhr) {

    if (xhr.responseJSON) {

        if (xhr.responseJSON.errors) {

            $.each(xhr.responseJSON.errors,
                function (key, value) {

                    toastr.error(value[0]);
                });

            return;
        }

        toastr.error(xhr.responseJSON.message);
    }
    else {

        toastr.error('An unexpected error occurred.');
    }
}



function formatDate(dateStr) {

    if (!dateStr) return '';

    const date = new Date(dateStr);

    const year = date.getFullYear();
    const month = ('0' + (date.getMonth() + 1)).slice(-2);
    const day = ('0' + date.getDate()).slice(-2);

    return `${year}-${month}-${day}`;
}


let cart = [];
let posUpdateCart = [];


function createLineKey(menuId, variationId, addonIds, toppingIds, remarks) {
    return [
        menuId,
        variationId || "no-variation",
        addonIds.sort().join("-") || "no-addon",
        toppingIds.sort().join("-") || "no-topping",
        remarks || ""
    ].join("|");
}




function mapOrderDataToCart(
    orderDetails,
    variations = [],
    addons = [],
    toppings = []
) {

    return orderDetails.map(detail => {


        const detailId =
            detail.ordersDetailId ??
            detail.OrdersDetailId;



        const variationRows =
            variations.filter(x =>
                (x.ordersDetailId ??
                    x.OrdersDetailId) === detailId
            );


        const addonRows =
            addons.filter(x =>
                (x.ordersDetailId ??
                    x.OrdersDetailId) === detailId
            );


        const toppingRows =
            toppings.filter(x =>
                (x.ordersDetailId ??
                    x.OrdersDetailId) === detailId
            );



        const variation =
            variationRows.length
                ?
                {
                    menuVariationId:
                        variationRows[0].menuVariationId ??
                        variationRows[0].MenuVariationId,

                    name:
                        variationRows[0].menuVariationName ??
                        variationRows[0].MenuVariationName,

                    price: Number(
                        variationRows[0].variationPrice ??
                        variationRows[0].VariationPrice
                    )
                }
                :
                null;



        return {

            lineKey: createLineKey(
                detail.menuId ?? detail.MenuId,
                variation?.menuVariationId,
                addonRows.map(x => x.menuAddonId ?? x.MenuAddonId),
                toppingRows.map(x => x.menuToppingId ?? x.MenuToppingId),
                detail.remarks ?? ""
            ),


            ordersDetailId: detailId,

            menuId:
                detail.menuId ??
                detail.MenuId,


            name:
                detail.menuName ??
                detail.MenuName,


            unitPrice: Number(
                detail.unitPrice ??
                detail.UnitPrice
            ),


            basePrice: Number(
                detail.unitPrice ??
                detail.UnitPrice
            ),


            quantity:
                detail.quantity ??
                detail.Quantity,


            variation,


            addons: addonRows.map(x => ({
                menuAddonId: x.menuAddonId ?? x.MenuAddonId,
                name: x.menuAddonName ?? x.MenuAddonName,
                price: Number(x.addonPrice ?? x.AddonPrice)
            })),


            toppings: toppingRows.map(x => ({
                menuToppingId: x.menuToppingId ?? x.MenuToppingId,
                name: x.toppingName ?? x.ToppingName,
                price: Number(x.toppingPrice ?? x.ToppingPrice)
            })),

            status: detail.status ??
                detail.Status,

            isExisting: true,
            isDeleted: false
        };

    });

}



//Render Drawer for addons and toppings

// function renderDrawer(title, data, type) {

//     $("#drawerTitle").text(title);

//     let html = "";

//     if (!data || data.length === 0) {
//         html = `
//             <div class="text-center text-muted">
//                 No records found
//             </div>
//         `;
//     } else {

//         data.forEach(item => {

//             const id = type === "addon"
//                 ? item.menuAddonId
//                 : item.menuToppingId;

//             html += `
//     <div class="card mb-2 shadow-sm">
//         <div class="card-body py-2">
//             <div class="d-flex justify-content-between align-items-center">

//                 <div>
//                     <h6 class="mb-1">${item.name}</h6>
//                     <span class="text-muted">
//                         Rs ${item.price.toFixed(2)}
//                     </span>
//                 </div>

//                 <div class="d-flex align-items-center gap-2">

//                     <span class="badge bg-primary">
//                         #${id}
//                     </span>

//                     <button
//                         type="button"
//                         class="btn btn-sm btn-outline-primary edit-item"
//                         data-type="${type}"
//                         data-id="${id}">
//                         <i class="fa-solid fa-pen"></i>
//                     </button>

//                 </div>

//             </div>
//         </div>
//     </div>
// `;
//         });
//     }

//     $("#drawerContent").html(html);

//     const drawer = new bootstrap.Offcanvas("#itemDrawer");
//     drawer.show();
// }




function renderDrawer(title, data, type) {

    $("#drawerTitle").text(title);

    let html = "";

    if (!data || data.length === 0) {

        html = `
            <div class="text-center text-muted">
                No records found
            </div>
        `;
    }
    else {

        data.forEach(item => {

            if (type === "token") {
                $("#btnCreateToken").removeClass("d-none");
            }
            else {
                $("#btnCreateToken").addClass("d-none");
            }

            if (type === "token") {

                html += `
                <div class="card mb-2 shadow-sm">
                    <div class="card-body">

                        <div class="d-flex justify-content-between align-items-start">

                            <div>
                                <h6 class="mb-1">
                                    ${item.name}
                                </h6>

                                <div class="small text-muted">
                                    Alias: ${item.alias ?? "-"}
                                </div>

                                <div class="small">
                                    ${item.description ?? ""}
                                </div>
                            </div>

                            <div class="d-flex align-items-center gap-2">

                                <span class="badge bg-primary">
                                    #${item.tokenTypeId}
                                </span>

                                <button
                                    type="button"
                                    class="btn btn-sm btn-outline-primary edit-item"
                                    data-type="token"
                                    data-id="${item.tokenTypeId}">
                                    <i class="fa-solid fa-pen"></i>
                                </button>

                            </div>

                        </div>

                    </div>
                </div>`;
            }
            else {

                const id = type === "addon"
                    ? item.menuAddonId
                    : item.menuToppingId;

                html += `
                <div class="card mb-2 shadow-sm">
                    <div class="card-body py-2">

                        <div class="d-flex justify-content-between align-items-center">

                            <div>
                                <h6 class="mb-1">${item.name}</h6>
                                <span class="text-muted">
                                    Rs ${item.price.toFixed(2)}
                                </span>
                            </div>

                            <div class="d-flex align-items-center gap-2">

                                <span class="badge bg-primary">
                                    #${id}
                                </span>

                                <button
                                    type="button"
                                    class="btn btn-sm btn-outline-primary edit-item"
                                    data-type="${type}"
                                    data-id="${id}">
                                    <i class="fa-solid fa-pen"></i>
                                </button>

                                  <button
                                    type="button"
                                    class="btn btn-sm btn-outline-primary delete-${type}"
                                    data-type="${type}"
                                    data-${type}-name=${item.name}
                                    data-${type}-id="${id}">
                                    <i class="fa-solid fa-trash"></i>
                                </button>

                            </div>

                        </div>

                    </div>
                </div>`;
            }
        });
    }

    $("#drawerContent").html(html);

    const drawer =
        bootstrap.Offcanvas.getOrCreateInstance("#itemDrawer");

    drawer.show();
}

$(document).on("click", ".edit-item", function () {

    const id = $(this).data("id");
    const type = $(this).data("type");

    if (type === "addon") {

        // Load addon details
        loadAddonById(id);

        $("#updateAddonModal").modal("show");
    }
    else if (type === "topping") {

        // Load topping details
        loadToppingById(id);

        $("#UpdateToppingModal").modal("show");
    }
    else if (type === "token") {

        // Load topping details
        loadTokenById(id);

        $("#UpdateTokenTypeModal").modal("show");
    }

});

const systemSetting = JSON.parse(localStorage.getItem('systemSetting'));
let userData = JSON.parse(localStorage.getItem('userData'));

// Normalize — settings may come through as boolean or string "true"/"false"
const isVat = toBool(systemSetting.IsVat);
const isMenuVatInclusive = toBool(systemSetting.IsMenuVatInclusive);




function round2(num) {
    return Number(num.toFixed(2));
}

function toBool(val) {
    return val === true || val === "true";
}