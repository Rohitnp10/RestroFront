function loadPrinterById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetPrinterById?PrinterId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;
            const $form = $('#UpdatePrinterForm');

            $('#PrinterId').val(data.printerId);
            $form.find('input[name="Name"]').val(data.name ?? '');

            // Drive the cascade so only the field matching the saved ConnectionType shows.
            $('#UpdatePrinterConnectionType')
                .val(data.connectionType)
                .trigger('change');

            if (data.connectionType == 1) {
                $form.find('input[name="IpAddress"]').val(data.ipAddress ?? '');
                $form.find('input[name="Port"]').val(data.port ?? 9100);
            }
            else if (data.connectionType == 2) {
                $form.find('input[name="PrinterName"]').val(data.printerName ?? '');
            }

            $form.find('select[name="TokenTypeId"]').val(data.tokenTypeId ?? '');
            $form.find('select[name="OutletId"]').val(data.outletId ?? '');
            $form.find('#UpdatePrinterIsActive').prop('checked', data.isActive);

            $('#updatePrinterModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

// Bind edit icon
$(document).on('click', '.editPrinter', function () {
    var printerId = $(this).data('printer-id');
    loadPrinterById(printerId);
});
