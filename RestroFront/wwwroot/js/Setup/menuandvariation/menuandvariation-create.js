$(document).ready(function () {


});




$(document).on('click', '[data-bs-target="#createMenuandVariationModal"]', function () {

    let menuHeaderId = $(this).data('menuheader-id');
    $('#PopupMenuHeaderId').val(menuHeaderId);
    loadMenuById(menuHeaderId);

});


//loadMenuHeaderById

function loadMenuById(id) {

    ajaxGet({
        url: getBaseUrl() + 'MenuHeader/getMenuHeaderById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;
                $(".headerTitle").text(data.title)
            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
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
                        class="btn btn-danger removeVariation">

                    <i class="fa fa-trash"></i>

                </button>

            </div>

        </div>
    `;

    $('#displayVariationSections').append(html);

});


//Remove Variations from Ui
$(document).on('click', '.removeVariation', function () {

    $(this)
        .closest('.variation-row')
        .remove();

});


function buildCreateMenuPayload() {

    let variations = [];

    $('.variation-row').each(function () {

        let variationName =
            $(this).find('.variation-name').val();

        let variationPrice =
            $(this).find('.variation-price').val();

        if (variationName &&
            variationName.trim() !== '') {

            variations.push({

                menuVariationId: 0,
                menuId: 0,
                name: variationName,
                price: parseFloat(variationPrice) || 0,
                isDefault: false

            });
        }

    });

    return {

        menuId: 0,

        menuHeaderId:
            parseInt($('#PopupMenuHeaderId').val()) || 0,

        name:
            $('#ItemName').val(),

        description:
            $('#ItemDescription').val(),

        price:
            parseFloat($('#MenuItemPrice').val()) || 0,

        tokenTypeId: parseInt($('#tokenTypeId').val()) || 0,

        imagePath: null,

        sortOrder: 0,

        isPopular: false,

        isFree: false,

        userId: userData.userId,

        mode: userData.mode,

        branchId: userData.branchId,

        menuVariations: variations

    };
}


$("#SaveMenuandVariation").on("click", function () {
    Loader.show("Saving Menu");

    $('#SaveMenuandVariation').prop('disabled', true);


    const model = buildCreateMenuPayload();

    const formData = new FormData();

    formData.append("menuJson", JSON.stringify(model));

    const file = $("#MenuFileAttachment")[0].files[0];

    if (file) {
        formData.append("attachment", file);
    }

    $.ajax({

        url: '/Menu/Create',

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

                Toast.success("Menu Saved Successfully");

                setTimeout(() => {
                    window.location.reload();
                }, 1000);
                $('#SaveMenuandVariation').prop('disabled', false);


            } else {
                Toast.error(res.message);
                setTimeout(() => {
                    window.location.reload();
                }, 1000);
                $('#SaveMenuandVariation').prop('disabled', false);

            }
        },

        error: function (xhr) {

            Toast.error("Something went wrong");
            Loader.hide();
            $('#SaveMenuandVariation').prop('disabled', false);

            console.log(xhr);

        }

    });

});




$('#createMenuandVariationModal').on('hidden.bs.modal', function () {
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
    $('#displayVariationSections').empty();

    // Hide variation section
    $('.VariationsSection').hide();

    // Show item price again if you hide it when variations are added
    $('.ItemPriceDiv').show();
}