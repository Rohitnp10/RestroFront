
let currentMenuAddonMappings = [];


$(document).on('click', '[data-bs-target="#mapMenuandAddonModal"]', function () {

    let menuId = $(this).data('menu-id');
    $('#MapPopupMenuId').val(menuId);
    loadMappedAddonByMenuId(menuId);

});





function loadMappedAddonByMenuId(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetMenuMappedAddonsByMenuId?MenuId=' + id,

        success: function (res) {

            if (res.success) {

                renderMenuAddons(res.data);


            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}


function renderMenuAddons(data) {
    //Assigning MappedIds to currentMenuAddonMappings for later use in create and update operations
    data.mappedAddonMenus.forEach(x => {
        currentMenuAddonMappings.push(x.menuAddonMappingId);
    }); 

    let html = `
        <div class="row g-3">
    `;

    data.menuAddonDtos.forEach(addon => {

        // Find mapped addon
        let mappedAddon = data.mappedAddonMenus
            .find(x => x.menuAddonId === addon.menuAddonId);

        let isChecked = mappedAddon ? "checked" : "";

        let menuAddonMappingId =
            mappedAddon?.menuAddonMappingId || 0;

        html += `
            <div class="col-md-4 col-sm-6">

                <div class="card addon-card shadow-sm border-0">

                    <div class="card-body py-2 px-3">

                        <div class="form-check d-flex align-items-center">

                            <input class="form-check-input addon-checkbox me-2"
                                   type="checkbox"
                                   value="${addon.menuAddonId}"
                                   data-menu-addon-mapping-id="${menuAddonMappingId}"
                                   id="addon_${addon.menuAddonId}"
                                   ${isChecked}>

                            <label class="form-check-label w-100"
                                   for="addon_${addon.menuAddonId}">

                                <div class="d-flex justify-content-between">

                                    <span>
                                        ${addon.name}
                                    </span>

                                    <span class="text-success fw-bold">
                                        Rs ${addon.price}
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

    $(".mapandUnmappedaddonLists").html(html);
}
