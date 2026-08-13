function loadCompanyById(id) {

    ajaxGet({
        url: getBaseUrl() + 'Company/GetById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#CompanyId').val(data.CompanyId);
                $('#Name').val(data.name);
                $('#Description').val(data.description);
                $('#Price').val(data.price);
                $('#SortOrder').val(data.sortOrder);
                $('#CompanyHeaderId').val(data.CompanyHeaderId);
                $('#CompanyId').val(data.CompanyId);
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