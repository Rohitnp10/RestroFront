$(document).on('click', '[data-bs-target="#updateEpayModal"]', function () {

    let EpayId = $(this).data('menu-header-id');
    $('#UpdateEpayId').val(EpayId);
    loadEpayById(EpayId);

});


function loadEpayById(id) {

    ajaxGet({
        url: getBaseUrl() + 'Epay/getEpayById?id=' + id,

        success: function (res) {

            if (res.success) {

                const data = res.data;

                $('#UpdateEpayId').val(data.EpayId);
                $('#UpdateEpayTitle').val(data.title);
                $('#UpdateEpayDescription').val(data.description);

            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}