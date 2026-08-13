$(document).on('click', '[data-bs-target="#createMenuandVariationModal"]', function () {
    loadTokenTypes();
});


function loadTokenTypes() {

    ajaxGet({
        url: getBaseUrl() + 'GetAllTokenTypes',

        success: function (res) {

            if (res.success) {

                const data = res.data.items;

                let html = `
                    <label for="tokenTypeId" class="form-label">Token Type</label>
                    <select class="form-select" id="tokenTypeId" name="tokenTypeId">
                        <option value="">-- Select Token Type --</option>
                `;

                data.forEach(item => {
                    html += `
                        <option value="${item.tokenTypeId}">
                            ${item.name}
                        </option>
                    `;
                });

                html += `</select>`;

                $('.tokenTypeDiv').html(html);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}





//Update Menuand Variation

$(document).on('click', '[data-bs-target="#updateMenuandVariationModal"]', function () {
    loadUpdateTokenTypes();
});


function loadUpdateTokenTypes() {

    ajaxGet({
        url: getBaseUrl() + 'GetAllTokenTypes',

        success: function (res) {

            if (res.success) {

                const data = res.data.items;

                let html = `
                    <label for="UpdatetokenTypeId" class="form-label">Token Type</label>
                    <select class="form-select" id="UpdatetokenTypeId" name="UpdatetokenTypeId">
                        <option value="">-- Select Token Type --</option>
                `;

                data.forEach(item => {
                    html += `
                        <option value="${item.tokenTypeId}">
                            ${item.name}
                        </option>
                    `;
                });

                html += `</select>`;

                $('.updatetokenTypeDiv').html(html);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}