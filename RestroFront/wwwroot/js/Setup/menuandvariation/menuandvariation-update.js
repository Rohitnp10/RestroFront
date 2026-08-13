$(document).ready(function () {


});

$(document).on('click', '[data-bs-target="#updateMenuandVariationModal"]', function () {

    let menuHeaderId = $(this).data('menuheader-id');
    const menuId = $(this).data("menu-id");

    $('#UpdatePopupMenuHeaderId').val(menuHeaderId);
    $('#UpdatePopupMenuId').val(menuId);
    loadMenuVariationsByMenuId(menuId, menuHeaderId);


});



//loadMenuvariationByMenuId

function loadMenuVariationsByMenuId(id, menuHeaderId) {

    ajaxGet({
        url: getBaseUrl() + 'getMenuVariationById?MenuId=' + id + '&MenuHeaderId=' + menuHeaderId,

        success: function (res) {

            if (res.success) {


                //Update PopupMenuHeader Title
                $('.UpdateheaderTitle').text(res.data.menuHeaderDto.title);

                //Update MenuName
                $("#UpdateItemName").val(res.data.menuDto.name);
                $("#UpdateItemDescription").val(res.data.menuDto.description);
                $("#UpdatetokenTypeId").val(res.data.menuDto.tokenTypeId);

                if (res.data.menuVariationDtos.length > 0) {
                    $('.UpdateItemPriceDiv').hide();
                    renderMenuVariations(res.data.menuVariationDtos);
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


function renderMenuVariations(data) {

    let html = "";

    if (!data || data.length === 0) {
        $("#displayUpdateVariationSections").html("<p>No variations found</p>");
        return;
    }

    data.forEach(x => {

        html += `
            <div class="row variation-row mt-2" 
                 data-id="${x.menuVariationId}">

                <div class="col-md-4">
                    <div class="form-floating">
                        <input type="text"
                               class="form-control variation-name"
                               value="${x.name ?? ''}">
                        <label>Variation Name *</label>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="form-floating">
                        <input type="number"
                               class="form-control variation-price"
                               value="${x.price ?? 0}">
                        <label>Variation Price *</label>
                    </div>
                </div>

                <div class="col-md-2">
                    <button type="button"
                            class="btn btn-danger removeUpdateVariation">
                        <i class="fa fa-trash"></i>
                    </button>
                </div>

            </div>
        `;
    });

    // 🔥 IMPORTANT: clear first then set
    $("#displayUpdateVariationSections").empty().html(html);
}


$(document).on('click', '.btn-add-variation', function () {

    $('.ItemPriceDiv').hide();
    $('.VariationsSection').show();


    let html = `
        <div class="row variation-row mt-2">

            <div class="col-md-4">

                <div class="form-floating">

                    <input type="text"
                           class="form-control variation-name"
                           placeholder="Variation Name">

                    <label>Variation Name *</label>

                </div>

            </div>

            <div class="col-md-3">

                <div class="form-floating">

                    <input type="number"
                           class="form-control variation-price"
                           value="0">

                    <label>Variation Price *</label>

                </div>

            </div>

            <div class="col-md-2">

                <button type="button"
                        class="btn btn-danger removeUpdateVariation">

                    <i class="fa fa-trash"></i>

                </button>

            </div>

        </div>
    `;

    $('#displayUpdateVariationSections').append(html);


});


//Remove Variations from Ui and Fron Db
$(document).on('click', '.removeUpdateVariation', function () {

    let row = $(this).closest('.variation-row');

    let variationId = row.data('id') || 0;
    if (variationId == 0) {
        row.remove();
    } else {
        if (confirm("This variation is already saved. Do you want to delete it?")) {
            alert('Abey badmey udhayengey isey');
        } else {
            return false;
        }
    }

    // $(this).closest('.variation-row').remove();

});


function buildMenuPayload() {

    let variations = [];

    $('#displayUpdateVariationSections .variation-row').each(function () {

        let variationId = $(this).data('id');

        let variationName =
            $(this).find('.variation-name').val();

        let variationPrice =
            $(this).find('.variation-price').val();

        if (variationName &&
            variationName.trim() !== '') {

            variations.push({

                menuVariationId: variationId || 0,
                menuId: parseInt($('#UpdatePopupMenuId').val()) || 0,
                name: variationName,
                price: parseFloat(variationPrice) || 0,
                isDefault: false

            });
        }
    });

    return {

        menuId: parseInt($('#UpdatePopupMenuId').val()) || 0,

        menuHeaderId:
            parseInt($('#UpdatePopupMenuHeaderId').val()) || 0,

        name:
            $('#UpdateItemName').val(),

        description:
            $('#UpdateItemDescription').val(),

        price:
            parseFloat($('#UpdateMenuItemPrice').val()) || 0,

        tokenTypeId:
            parseInt($('#UpdatetokenTypeId').val()) || 0,

        imagePath: null,

        sortOrder: 0,

        isPopular: false,

        isFree: false,

        userId: userData.userId,

        mode : userData.mode,

        branchId: userData.branchId,

        menuVariations: variations
    };
}

$("#UpdateSaveMenuandVariation").on("click", function () {

    const model = buildMenuPayload();

    const formData = new FormData();

    formData.append(
        "menuJson",
        JSON.stringify(model)
    );

    const file =
        $("#UpdateMenuFileAttachment")[0].files[0];

    if (file) {
        formData.append("attachment", file);
    }

    $.ajax({

        url: '/Menu/Edit',

        type: 'POST',

        data: formData,

        processData: false,
        contentType: false,

        headers: {
            "RequestVerificationToken":
                $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (res) {

            if (res.success) {

                toastr.success("Menu Updated Successfully");

                setTimeout(() => {
                    window.location.reload();
                }, 1000);

            } else {

                toastr.error(res.message);

            }
        },

        error: function (xhr) {

            toastr.error("Something went wrong");

            console.log(xhr);

        }
    });
});

$('#updateMenuandVariationModal').on('hidden.bs.modal', function () {
    clearMenuModal();
});

function clearMenuModal() {
    // Hidden fields
    $('#PopupMenuHeaderId').val('');

    // Main menu fields
    $('#ItemName').val('');
    $('#MenuItemPrice').val(0);

    $('textarea').val('');

    // Remove all dynamic variations
    $('#displayUpdateVariationSections').empty();

    // Hide variation section
    $('.VariationsSection').hide();

    // Show item price again if you hide it when variations are added
    $('.ItemPriceDiv').show();
}