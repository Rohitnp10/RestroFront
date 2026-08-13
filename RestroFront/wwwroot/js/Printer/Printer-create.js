$(function () {

    wirePrinterCascade('Create');

    $('#btnPrinterSave').on('click', function () {
        savePrinter();
    });

    $('#btnPrinterCreateClear').on('click', function () {
        clearCreatePrinterForm();
    });

    $('#CreatePrinterConnectionType').on('change', function () {
        applyPrinterCascade('Create');
    });

    $('#addPrinterModal').on('shown.bs.modal', function () {
        applyPrinterCascade('Create');
    });
});

function printerIds(prefix) {
    return {
        connectionType: '#' + prefix + 'PrinterConnectionType',
        networkWrapper: '#' + prefix + 'PrinterNetworkWrapper',
        usbWrapper: '#' + prefix + 'PrinterUsbWrapper'
    };
}

function wirePrinterCascade(prefix) {
    const ids = printerIds(prefix);

    $(document).off('change', ids.connectionType).on('change', ids.connectionType, function () {
        applyPrinterCascade(prefix);
    });
}

function applyPrinterCascade(prefix) {
    const ids = printerIds(prefix);
    const value = $(ids.connectionType).val();

    $(ids.networkWrapper).toggleClass('d-none', value !== '1');
    $(ids.usbWrapper).toggleClass('d-none', value !== '2');

    if (value !== '1') {
        $(ids.networkWrapper).find('input[name="IpAddress"]').val('');
        $(ids.networkWrapper).find('input[name="Port"]').val('');
    }

    if (value !== '2') {
        $(ids.usbWrapper).find('input[name="PrinterName"]').val('');
    }
}

function clearCreatePrinterForm() {
    const $form = $('#CreatePrinterForm');
    $form[0].reset();
    applyPrinterCascade('Create');

    if ($form.data('validator')) {
        $form.validate().resetForm();
    }

    $form.find('.input-validation-error').removeClass('input-validation-error');
    $form.find('.field-validation-error').empty();
}

function savePrinter() {
    const btn = $('#btnPrinterSave');
    const $form = $('#CreatePrinterForm');
    $('#btnPrinterSave').prop('disabled', true);

    applyPrinterCascade('Create');


    if (!$('#CreatePrinterForm').valid()) {

        const validator = $('#CreatePrinterForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnPrinterSave').prop('disabled', false);

        return;
    }

    if (!$form.valid()) {
        $('#btnPrinterSave').prop('disabled', false);

        return;
    }

    const connectionType = $('#CreatePrinterConnectionType').val();

    const model = {
        Name: $('#CreatePrinterForm input[name="Name"]').val(),
        ConnectionType: parseInt(connectionType, 10),
        IpAddress: connectionType === '1' ? $('#CreatePrinterForm input[name="IpAddress"]').val() : null,
        Port: connectionType === '1' ? (parseInt($('#CreatePrinterForm input[name="Port"]').val(), 10) || 9100) : null,
        PrinterName: connectionType === '2' ? $('#CreatePrinterForm input[name="PrinterName"]').val() : null,
        TokenTypeId: parseInt($('#CreateTokenTypeId').val(), 10),
        OutletId: parseInt($('#CreateOutletId').val(), 10),
        IsActive: $('#CreatePrinterIsActive').is(':checked'),
        userId: userData.userId,
        branchId: userData.branchId,
        mode: userData.mode
    };

    setButtonLoading(btn, true);

    // NOTE: no need to manually grab/pass the antiforgery token here - ajaxPost already
    // reads the __RequestVerificationToken hidden field and sets the header itself.
    ajaxPost({
        url: getBaseUrl() + 'Printer/Create',
        data: model,
        success: function (response) {
            if (response.success) {
                Toast.success(response.message);
                setTimeout(function () {
                    window.location.href = getBaseUrl() + 'Printer';
                }, 1000);
                $('#btnPrinterSave').prop('disabled', false);

            } else {
                Toast.error(response.message);
                $('#btnPrinterSave').prop('disabled', false);

            }
        },
        error: function (xhr) {
            handleAjaxError(xhr);
            $('#btnPrinterSave').prop('disabled', false);

        },
        complete: function () {
            setButtonLoading(btn, false);
        }
    });
}
