$(document).on("click", "#SaveMenuandToppingMap", function () {

    let selectedToppings = [];

    $(".topping-checkbox:checked").each(function () {

        selectedToppings.push({

            menuToppingId:
                parseInt($(this).val()),

            menuToppingMappingId:
                parseInt($(this).data("menu-topping-mapping-id")) || 0,

            menuId:
                parseInt($("#MapPopupMenuId").val()),

            menuVariationId:
                parseInt($("#MapPopupVariationId").val()) || 0
        });

    });

    // Existing mappings loaded from DB
    let currentMenuToppingMappingIds = [];

    $(".topping-checkbox").each(function () {

        let mappingId =
            parseInt($(this).data("menu-topping-mapping-id")) || 0;

        if (mappingId > 0) {

            currentMenuToppingMappingIds.push(mappingId);
        }
    });

    const model = {

        menuToppingMappings: selectedToppings,

        currentMenuToppingMappingIds:
            currentMenuToppingMappingIds
    };

    console.log(model);

    $.ajax({

        url: '/CreateUpdateBulkMenuTopping',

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
                    "Topping Mapping Saved Successfully"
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