$(document).on('click', '[data-bs-target="#tableUpdateModal"]', function () {

    let tableId = $(this).data('table-id');
    $('#TableId').val(tableId);
    loadTableById(tableId);

});






function loadTableById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetTableById?TableId=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#TableId').val(data.tableId);

                $('#UpdateOutletId')
                    .val(data.outletId)
                    .trigger('change');

                $('#UpdateName').val(data.name);

                $('#UpdateCapacity').val(data.capacity);

                $('#UpdateRemarks').val(data.remarks);

                $('#UpdateIsOccupied')
                    .prop('checked', data.isOccupied);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}





$(".outletfilter").on("change", function () {
    let outletId = $(this).val();

    if (!outletId) {
        return;
    }

    window.location.href =
        getBaseUrl() + "Table/Index?OutletId=" + outletId;
});