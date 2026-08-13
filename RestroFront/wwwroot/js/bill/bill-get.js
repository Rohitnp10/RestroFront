$(document).on('click', '.btn-sync-bill', function () {
    var $btn = $(this);
    var billId = $btn.data('bill-id');

    $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm"></span>');

    ajaxPostWithFile({

        url: getBaseUrl() + 'BillReport/SyncBill?billId=' + billId,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'bill-report';

                }, 1000);
                $btn.prop('disabled', false).html('<span class="spinner-border spinner-border-sm"></span>');

            }
            else {

                toastr.error(response.message);
                $btn.prop('disabled', false).html('<span class="spinner-border spinner-border-sm"></span>');

            }
        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $btn.prop('disabled', false).html('<span class="spinner-border spinner-border-sm"></span>');

        },

        complete: function () {

            // setButtonLoading(btn, false);
        }
    });
});




//BillPrint

async function printBill(billId, orderId, formats) {
    try {
        const res = await fetch(
            `/BillReport/PrintBillFormat?billId=${billId}&orderId=${orderId}&${formats.map(f => `formats=${f}`).join('&')}`,
            { method: 'POST' }
        );
        const json = await res.json();

        if (json.success) {
            alert('Bill queued for printing.');
        } else {
            alert('Print failed: ' + json.message);
        }
    } catch (err) {
        console.error('Print request failed', err);
        alert('Print request failed.');
    }
}