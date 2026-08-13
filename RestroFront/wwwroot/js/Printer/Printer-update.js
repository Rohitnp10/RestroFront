$(function () {

    wirePrinterCascade('Update');

    $('#btnPrinterUpdate').on('click', function () {
        updatePrinter();
    });

    $('#btnPrinterUpdateClear').on('click', function () {
        clearUpdatePrinterForm();
    });

    $('#UpdatePrinterConnectionType').on('change', function () {
        applyPrinterCascade('Update');
    });

    $('#updatePrinterModal').on('shown.bs.modal', function () {
        applyPrinterCascade('Update');
    });
});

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

            $('#UpdatePrinterId').val(data.printerId);
            $form.find('input[name="Name"]').val(data.name ?? '');
            $form.find('#UpdatePrinterConnectionType').val(data.connectionType ?? '').trigger('change');

            if (String(data.connectionType) === '1') {
                $form.find('input[name="IpAddress"]').val(data.ipAddress ?? '');
                $form.find('input[name="Port"]').val(data.port ?? 9100);
            } else if (String(data.connectionType) === '2') {
                $form.find('input[name="PrinterName"]').val(data.printerName ?? '');
            }

            $form.find('#UpdateTokenTypeId').val(data.tokenTypeId ?? '');
            $form.find('#UpdateOutletId').val(data.outletId ?? '');
            $form.find('#UpdatePrinterIsActive').prop('checked', data.isActive);

            $('#updatePrinterModal').modal('show');
        },
        error: function () {
            toastr.error('Failed to load data');
        }
    });
}

$(document).on('click', '.editPrinter', function () {
    const printerId = $(this).data('printer-id');
    loadPrinterById(printerId);
});

function clearUpdatePrinterForm() {
    const $form = $('#UpdatePrinterForm');

    if ($form.data('validator')) {
        $form.validate().resetForm();
    }

    $form.find('.input-validation-error').removeClass('input-validation-error');
    $form.find('.field-validation-error').empty();
}

function updatePrinter() {

    $('#btnPrinterUpdate').prop('disabled', true);


    const btn = $('#btnPrinterUpdate');
    const $form = $('#UpdatePrinterForm');

    if (!$('#UpdatePrinterForm').valid()) {

        const validator = $('#UpdatePrinterForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnPrinterUpdate').prop('disabled', false);

        return;
    }

    applyPrinterCascade('Update');

    if (!$form.valid()) {
        $('#btnPrinterUpdate').prop('disabled', false);

        return;
    }

    const connectionType = $('#UpdatePrinterConnectionType').val();

    const payload = {
        PrinterId: parseInt($('#UpdatePrinterId').val(), 10),
        Name: $('#UpdatePrinterForm input[name="Name"]').val(),
        ConnectionType: parseInt(connectionType, 10),
        IpAddress: connectionType === '1' ? $('#UpdatePrinterForm input[name="IpAddress"]').val() : null,
        Port: connectionType === '1' ? (parseInt($('#UpdatePrinterForm input[name="Port"]').val(), 10) || 9100) : null,
        PrinterName: connectionType === '2' ? $('#UpdatePrinterForm input[name="PrinterName"]').val() : null,
        TokenTypeId: parseInt($('#UpdateTokenTypeId').val(), 10),
        OutletId: parseInt($('#UpdateOutletId').val(), 10),
        IsActive: $('#UpdatePrinterIsActive').is(':checked'),
        userId: userData.userId,
        branchId: userData.branchId,
        mode: userData.mode
    };

    setButtonLoading(btn, true);

    ajaxPost({
        url: getBaseUrl() + 'Printer/Edit',
        data: payload,
        success: function (res) {
            if (res.success) {
                Toast.success(res.message);
                setTimeout(function () {
                    window.location.href = getBaseUrl() + 'Printer';
                }, 1000);
                $('#btnPrinterUpdate').prop('disabled', false);

            } else {
                Toast.error(res.message);
                $('#btnPrinterUpdate').prop('disabled', false);

            }
        },
        error: function (xhr) {
            $('#btnPrinterUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        },
        complete: function () {
            $('#btnPrinterUpdate').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}
