function loadPosCardById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetPosCardById?PosCardId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            $('#PosCardId').val(data.posCardId);
            $('input[name="Name"]').val(data.name ?? '');
            $('textarea[name="Description"]').val(data.description ?? '');

            $('#updatePosCardModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

$(document).on('click', '.editPosCard', function () {
    var posCardId = $(this).data('poscard-id');
    loadPosCardById(posCardId);
});
