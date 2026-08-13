function loadMenuById(id) {

    ajaxGet({
        url: getBaseUrl() + 'Menu/GetById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#MenuId').val(data.menuId);
                $('#Name').val(data.name);
                $('#Description').val(data.description);
                $('#Price').val(data.price);
                $('#SortOrder').val(data.sortOrder);
                $('#MenuHeaderId').val(data.menuHeaderId);
                $('#TokenTypeId').val(data.tokenTypeId);
                $('#IsPopular').prop('checked', data.isPopular);
                $('#IsFree').prop('checked', data.isFree);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}