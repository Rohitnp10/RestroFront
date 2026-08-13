let searchTimer;

$(document).on('input', '#filterPosMenu', function () {

    let searchText = $(this).val().trim();

    $("#clearSearch").toggle(searchText.length > 0);

    clearTimeout(searchTimer);

    searchTimer = setTimeout(function () {

        if (searchText.length > 0) {
            GetAllMenusandItems(searchText);
        } else {
            $("#menuSearchResults").empty();
        }
        // $(".order-list").hide();
        // $(".calculations-summary").hide();

    }, 300);
});

$(document).on('click', '#clearSearch', function () {

    $("#filterPosMenu").val('');
    $("#menuSearchResults").empty();
    $(this).hide();
    // $(".order-list").show();
    // $(".calculations-summary").show();
});


// $(document).on('input', '#filterPosMenu', function () {
//     var SearchText = $("#filterPosMenu").val();
//     GetAllMenusandItems(SearchText);

// });



// function GetAllMenusandItems(SearchText) {

//     ajaxGet({
//         url: getBaseUrl() + 'GetAllMenusandItems?SearchText=' + encodeURIComponent(SearchText),

//         success: function (res) {

//             if (res.success) {

//                 renderSearchResults(res.data);

//             } else {

//                 $("#menuSearchResults").html(
//                     '<div class="no-data">No data found</div>'
//                 );
//             }
//         },

//         error: function () {

//             $("#menuSearchResults").html(
//                 '<div class="no-data">Failed to load data</div>'
//             );
//         }
//     });
// }


// function renderSearchResults(data) {

//     let menus = data.filterMenus || [];
//     let variations = data.filtermenuVariations || [];

//     let html = '';

//     if (menus.length === 0 && variations.length === 0) {

//         $("#menuSearchResults").html(
//             '<div class="no-data">No data found</div>'
//         );

//         return;
//     }

//     menus.forEach(menu => {

//         let menuVariations = variations.filter(
//             x => x.menuId === menu.menuId
//         );

//         let minPrice = 0;
//         let maxPrice = 0;

//         if (menuVariations.length > 0) {

//             let prices = menuVariations.map(x => x.price);

//             minPrice = Math.min(...prices);
//             maxPrice = Math.max(...prices);
//         }

//         html += `
//             <div class="menu-card">

//                 <img src="${menu.imagePath || '/images/menu-placeholder.png'}"
//                      alt="${menu.name}" />

//                 <div class="menu-info">

//                     <div class="menu-name">
//                         ${menu.name}
//                     </div>

//                     <div class="menu-price">
//                         ${menuVariations.length > 0
//                 ? `Rs ${minPrice} - Rs ${maxPrice}`
//                 : `Rs ${menu.price}`
//             }
//                     </div>

//                     <div class="menu-action mt-2">
//                         ${menuVariations.length > 0
//                 ? `
//                                 <button
//                                     class="btn btn-warning btn-sm btn-customize-menu pos-btn-variationandaddon-customize"
//                                     data-menuid="${menu.menuId}"
//                                     data-id="${menu.menuId}"
//                                     data-name="${menu.name}">
//                                     Customize & Add New
//                                 </button>
//                               `
//                 : `
//                                 <button
//                                     class="btn btn-warning btn-sm pos-btn-add-cart"
//                                     data-menuid="${menu.menuId}"
//                                     data-id="${menu.menuId}"
//                                     data-name="${menu.name}">
//                                     Add To Cart
//                                 </button>
//                               `
//             }
//                     </div>

//                 </div>

//             </div>
//         `;
//     });

//     $("#menuSearchResults").html(html);
// }

function GetAllMenusandItems(SearchText) {
    ajaxGet({
        url: getBaseUrl() + 'GetAllMenusandItems?SearchText=' + encodeURIComponent(SearchText),
        success: function (res) {
            if (res.success) {
                renderSearchResults(res.data);
            } else {
                $("#menuSearchResults").html('<div class="no-data">No data found</div>');
            }
        },
        error: function () {
            $("#menuSearchResults").html('<div class="no-data">Failed to load data</div>');
        }
    });
}

function renderSearchResults(data) {

    let menus = data.filterMenus || [];
    let variations = data.filtermenuVariations || [];
    let addons = data.filtermenuAddons || []; // NEW

    if (menus.length === 0) {
        $("#menuSearchResults").html('<div class="no-data">No data found</div>');
        return;
    }

    let html = '';

    menus.forEach(menu => {

        let menuVariations = variations.filter(x => x.menuId === menu.menuId);
        let menuAddons = addons.filter(x => x.menuId === menu.menuId); // NEW

        // NEW: hasOptions now checks BOTH, same fix as the create/update drawer
        const hasOptions = menuVariations.length > 0 || menuAddons.length > 0;

        let minPrice = 0;
        let maxPrice = 0;

        if (menuVariations.length > 0) {
            let prices = menuVariations.map(x => x.price);
            minPrice = Math.min(...prices);
            maxPrice = Math.max(...prices);
        }

        html += `
            <div class="menu-card">

                <img src="${menu.imagePath || '/images/menu-placeholder.png'}"
                     alt="${menu.name}" />

                <div class="menu-info">

                    <div class="menu-name">
                        ${menu.name}
                    </div>

                    <div class="menu-price">
                        ${menuVariations.length > 0
                ? `Rs ${minPrice} - Rs ${maxPrice}`
                : `Rs ${menu.price}`
            }
                    </div>

                    <div class="menu-action mt-2">
                        ${hasOptions
                ? `
                                <button
                                    class="btn btn-warning btn-sm btn-customize-menu pos-btn-variationandaddon-customize"
                                    data-menuid="${menu.menuId}"
                                    data-id="${menu.menuId}"
                                    data-name="${menu.name}"
                                    data-price="${menu.price}">
                                    Customize & Add New
                                </button>
                              `
                : `
                                <button
                                    class="btn btn-warning btn-sm pos-btn-add-cart"
                                    data-menuid="${menu.menuId}"
                                    data-id="${menu.menuId}"
                                    data-name="${menu.name}">
                                    Add To Cart
                                </button>
                              `
            }
                    </div>

                </div>

            </div>
        `;
    });

    $("#menuSearchResults").html(html);
}



//Function to change Background Color of Current Selected OrderId
function HighlightSelectedOrder(orderId) {

    $('.order-card').removeClass('active-order');

    $('.pos-order-info').each(function () {

        let id = $(this).data('pos-order-id');

        if (id == orderId) {
            $(this)
                .find('.order-card')
                .addClass('active-order');
        }

    });
}