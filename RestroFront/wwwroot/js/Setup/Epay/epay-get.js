function loadEpayById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetEpayById?EpayId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            $('#EpayId').val(data.epayId);
            $('input[name="Name"]').val(data.name ?? '');
            $('textarea[name="Description"]').val(data.description ?? '');

            $('#updateEpayModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

$(document).on('click', '.editEpay', function () {
    var epayId = $(this).data('epay-id');
    loadEpayById(epayId);
});
