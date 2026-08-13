function loadPaymentOptionsById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetPaymentOptionsById?PaymentOptionsId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            $('#PaymentOptionsId').val(data.paymentOptionsId);
            $('input[name="Name"]').val(data.name ?? '');
            $('input[name="Alias"]').val(data.alias ?? '');
            $('input[name="Alias"]').prop('readonly', true);
            $('textarea[name="Description"]').val(data.description ?? '');

            $('#updatePaymentOptionsModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

$(document).on('click', '.editPaymentOptions', function () {
    var paymentOptionsId = $(this).data('paymentoptions-id');
    loadPaymentOptionsById(paymentOptionsId);
});
