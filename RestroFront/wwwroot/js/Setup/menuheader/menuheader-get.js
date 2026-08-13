$(document).on('click', '[data-bs-target="#updateMenuHeaderModal"]', function () {

    let menuHeaderId = $(this).data('menu-header-id');
    $('#UpdateMenuHeaderId').val(menuHeaderId);
    loadMenuHeaderById(menuHeaderId);

});


function loadMenuHeaderById(id) {

    ajaxGet({
        url: getBaseUrl() + 'MenuHeader/getMenuHeaderById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#UpdateMenuHeaderId').val(data.menuHeaderId);
                $('#UpdateMenuHeaderTitle').val(data.title);
                $('#UpdateMenuHeaderDescription').val(data.description);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}