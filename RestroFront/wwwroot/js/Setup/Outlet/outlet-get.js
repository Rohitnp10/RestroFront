$(document).on('click', '[data-bs-target="#outletUpdateModal"]', function () {

    let outletId = $(this).data('outlet-id');
    $('#OutletId').val(outletId);
    loadOutletById(outletId);

});






function loadOutletById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetOutletById?OutletId=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#OutletId').val(data.outletId);
                $('#UpdateOutletName').val(data.name);
                $('#UpdateOutletLocation').val(data.location);
                $('#UpdateOutletPhone').val(data.phoneNumber);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}