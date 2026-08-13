let toppingsData = [];




$(document).on("click", ".listaddon", function () {

    ajaxGet({
        url: getBaseUrl() + "getAllAddons",
        success: function (res) {

            renderDrawer(
                "Addons List",
                res.data.items || [],
                "addon"
            );
        }
    });

});






function loadAddonById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetAddonById?AddonId=' + id,

        success: function (res) {

            if (res.success) {
                const data = res.data;
                $("#UpdateMenuAddonId").val(data.menuAddonId);
                $("#UpdateAddonName").val(data.name);
                $("#UpdateAddonPrice").val(data.price);
                

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

