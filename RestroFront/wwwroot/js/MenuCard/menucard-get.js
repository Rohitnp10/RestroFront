// (function () {
//     let currentBranchId = null;

//     $(document).on("click", "#btnViewMenuCard", function () {
//         currentBranchId = $("body").data("branch-id") || window.currentBranchId || 1; // adjust source of branchId

//         $("#menuCardModalBody").html('<div class="text-center text-muted py-5">Loading...</div>');
//         $("#menuCardModal").modal("show");

//         ajaxGet({
//             url: getBaseUrl() + "MenuCard/Get?branchId=" + currentBranchId,
//             success: function (response) {
//                 if (response.success) {
//                     renderMenuCards(response.data);
//                 } else {
//                     $("#menuCardModalBody").html('<div class="text-center text-danger py-5">' + response.message + "</div>");
//                 }
//             },
//             error: function (xhr) {
//                 handleAjaxError(xhr);
//             }
//         });
//     });

//     $(document).on("click", "#btnDownloadMenuCard", function () {
//         if (!currentBranchId) return;
//         window.open(getBaseUrl() + "Menu-Card/Print-Pdf?branchId=" + currentBranchId, "_blank");
//     });

//     function renderMenuCards(data) {
//         if (!data || !data.menuHeaders || data.menuHeaders.length === 0) {
//             $("#menuCardModalBody").html('<div class="text-center text-muted py-5">No menu items found.</div>');
//             return;
//         }

//         let html = "";

//         data.menuHeaders.forEach(function (header) {
//             html += `<h5 class="mt-2 mb-3 pb-1" style="border-bottom:2px solid #0f3d3e;color:#0f3d3e;">${header.title}</h5>`;
//             html += `<div class="row g-3 mb-4">`;

//             header.menus.forEach(function (menu) {
//                 html += `<div class="col-md-4">
//                     <div class="card h-100 shadow-sm">
//                         <div class="card-body">
//                             <h6 class="card-title mb-1">${menu.name} ${menu.isPopular ? "⭐" : ""}</h6>
//                             <p class="text-muted small mb-1">${menu.description || ""}</p>
//                             <div class="fw-bold mb-2">${menu.isFree ? "Free" : "Rs " + Number(menu.price).toFixed(2)}</div>`;

//                 if (menu.variations && menu.variations.length) {
//                     html += `<div class="small fw-semibold text-secondary">Variations</div>`;
//                     menu.variations.forEach(v => {
//                         html += `<span class="badge bg-light text-dark border me-1 mb-1">${v.name} — Rs ${v.price}</span>`;
//                     });
//                 }

//                 if (menu.addons && menu.addons.length) {
//                     html += `<div class="small fw-semibold text-secondary mt-2">Addons</div>`;
//                     menu.addons.forEach(a => {
//                         html += `<span class="badge bg-light text-dark border me-1 mb-1">${a.name} — Rs ${a.price}</span>`;
//                     });
//                 }

//                 const toppings = (menu.variations || []).flatMap(v => v.toppings || []);
//                 const uniqueToppings = [...new Map(toppings.map(t => [t.menuToppingId, t])).values()];
//                 if (uniqueToppings.length) {
//                     html += `<div class="small fw-semibold text-secondary mt-2">Toppings</div>`;
//                     uniqueToppings.forEach(t => {
//                         html += `<span class="badge bg-light text-dark border me-1 mb-1">${t.name} — Rs ${t.price}</span>`;
//                     });
//                 }

//                 html += `</div></div></div>`;
//             });

//             html += `</div>`;
//         });

//         $("#menuCardModalBody").html(html);
//     }
// })();


(function () {
    let currentBranchId = null;

    $(document).on("click", "#btnViewMenuCard", function () {
        currentBranchId =
            $("body").data("branch-id") ||
            window.currentBranchId ||
            1;

        $("#menuCardModalBody").html(
            '<div class="text-center text-muted py-5">Loading...</div>'
        );

        $("#menuCardModal").modal("show");

        ajaxGet({
            url: getBaseUrl() + "MenuCard/Get?branchId=" + currentBranchId,

            success: function (response) {
                if (response.success) {
                    renderMenuCards(response.data);
                } else {
                    $("#menuCardModalBody").html(
                        '<div class="text-center text-danger py-5">' +
                        response.message +
                        "</div>"
                    );
                }
            },

            error: function (xhr) {
                handleAjaxError(xhr);
            }
        });
    });

    $(document).on("click", "#btnDownloadMenuCard", function () {
        if (!currentBranchId) return;

        window.open(
            getBaseUrl() +
            "Menu-Card/Print-Pdf?branchId=" +
            currentBranchId,
            "_blank"
        );
    });

    function renderMenuCards(data) {

        if (!data || !data.menuHeaders || data.menuHeaders.length === 0) {
            $("#menuCardModalBody").html(
                '<div class="text-center text-muted py-5">No menu items found.</div>'
            );
            return;
        }

        let html = "";

        data.menuHeaders.forEach(function (header) {

            html += `
                <h5 class="mt-2 mb-3 pb-1"
                    style="border-bottom:2px solid #0f3d3e;color:#0f3d3e;">
                    ${header.title}
                </h5>
            `;

            html += `<div class="menu-grid">`;

            header.menus.forEach(function (menu) {

                const hasOptions =
                    (menu.variations && menu.variations.length > 0) ||
                    (menu.addons && menu.addons.length > 0);

                // Image
                const hasImage =
                    menu.imagePath &&
                    menu.imagePath.trim() !== "";

                const imagePath = hasImage
                    ? menu.imagePath
                    : "";

                html += `
                    <div class="menu-card">

                        <div class="tile-image ${!hasImage ? "is-empty" : ""}">
                `;

                if (hasImage) {
                    html += `
                            <img src="${imagePath}"
                                 alt="${menu.name || "Menu Item"}"
                                 class="menu-card-image"
                                 loading="lazy" />
                    `;
                }

                html += `
                        </div>

                        <div class="menu-card-content">

                            <h6 class="card-title mb-1">
                                ${menu.name}
                                ${menu.isPopular ? "⭐" : ""}
                            </h6>

                            <p class="text-muted small mb-1">
                                ${menu.description || ""}
                            </p>

                            <div class="fw-bold mb-2">
                                ${menu.isFree
                        ? "Free"
                        : "Rs " + Number(menu.price).toFixed(2)
                    }
                            </div>
                `;

                // Variations
                if (menu.variations && menu.variations.length) {

                    html += `
                        <div class="small fw-semibold text-secondary">
                            Variations
                        </div>
                    `;

                    menu.variations.forEach(function (v) {
                        html += `
                            <span class="badge bg-light text-dark border me-1 mb-1">
                                ${v.name} — Rs ${Number(v.price).toFixed(2)}
                            </span>
                        `;
                    });
                }

                // Addons
                if (menu.addons && menu.addons.length) {

                    html += `
                        <div class="small fw-semibold text-secondary mt-2">
                            Addons
                        </div>
                    `;

                    menu.addons.forEach(function (a) {
                        html += `
                            <span class="badge bg-light text-dark border me-1 mb-1">
                                ${a.name} — Rs ${Number(a.price).toFixed(2)}
                            </span>
                        `;
                    });
                }

                // Toppings
                const toppings = (menu.variations || [])
                    .flatMap(v => v.toppings || []);

                const uniqueToppings = [
                    ...new Map(
                        toppings.map(t => [t.menuToppingId, t])
                    ).values()
                ];

                if (uniqueToppings.length) {

                    html += `
                        <div class="small fw-semibold text-secondary mt-2">
                            Toppings
                        </div>
                    `;

                    uniqueToppings.forEach(function (t) {
                        html += `
                            <span class="badge bg-light text-dark border me-1 mb-1">
                                ${t.name} — Rs ${Number(t.price).toFixed(2)}
                            </span>
                        `;
                    });
                }

                html += `
                        </div>
                    </div>
                `;
            });

            html += `</div>`;
        });

        $("#menuCardModalBody").html(html);
    }
})();