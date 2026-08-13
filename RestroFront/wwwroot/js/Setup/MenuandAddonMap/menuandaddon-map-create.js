$(document).on("click", "#SaveMenuandAddonMap", function () {

    let selectedAddons = [];

    $(".addon-checkbox:checked").each(function () {

        selectedAddons.push({

            menuAddonId:
                parseInt($(this).val()),

            menuAddonMappingId:
                parseInt($(this).data("menu-addon-mapping-id")) || 0,

            menuId:
                parseInt($("#MapPopupMenuId").val())

        });

    });

    // Existing mappings loaded from DB
    let currentMenuAddonMappingIds = [];

    $(".addon-checkbox").each(function () {

        let mappingId =
            parseInt($(this).data("menu-addon-mapping-id")) || 0;

        if (mappingId > 0) {

            currentMenuAddonMappingIds.push(mappingId);
        }
    });

    if (selectedAddons.length === 0) {

        toastr.warning("Please select at least one addon");
        return;
    }

    const model = {

        menuAddonMappings: selectedAddons,

        currentMenuAddonMappingIds:
            currentMenuAddonMappingIds
    };

    console.log(model);

    $.ajax({

        url: '/CreateUpdateBulkMenuAddon',

        type: 'POST',

        contentType: 'application/json',

        data: JSON.stringify(model),

        headers: {
            "RequestVerificationToken":
                $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (res) {

            if (res.success) {

                toastr.success(
                    "Addon Mapping Saved Successfully"
                );

                setTimeout(() => {

                    location.reload();

                }, 1000);

            }
            else {

                toastr.error(res.message);
            }
        },

        error: function (xhr) {

            toastr.error("Something went wrong");

            console.log(xhr);
        }

    });

});