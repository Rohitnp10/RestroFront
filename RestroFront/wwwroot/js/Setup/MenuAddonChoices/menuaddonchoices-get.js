function loadTableById(id) {

    ajaxGet({
        url: getBaseUrl() + 'Table/GetById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#TableId').val(data.TableId);
                $('#Name').val(data.name);
                $('#Description').val(data.description);
                $('#Price').val(data.price);
                $('#SortOrder').val(data.sortOrder);
                $('#TableHeaderId').val(data.TableHeaderId);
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