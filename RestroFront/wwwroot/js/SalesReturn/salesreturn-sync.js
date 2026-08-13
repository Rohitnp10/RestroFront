$(document).on('click', '.btn-sync-salesreturn', function () {
    var $btn = $(this);
    var salesReturnId = $btn.data('sales-return-id');

    $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm"></span>');

    ajaxPostWithFile({

        url: getBaseUrl() + 'SalesReturn/SyncSalesReturn?salesReturnId=' + salesReturnId,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'salesreturn';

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

            setButtonLoading(btn, false);
        }
    });
});