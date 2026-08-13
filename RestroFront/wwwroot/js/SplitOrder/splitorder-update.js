$(document).ready(function () {

    $('#btnUpdate').click(function () {

        updateMenuHeader();
    });

});

function updateMenuHeader() {

    const btn = $('#btnUpdate');

    const form = document.getElementById('MenuHeaderForm');

    const formData = new FormData(form);

    ajaxPostWithFile({

        url: getBaseUrl() + 'MenuHeader/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'MenuHeader';
                }, 1000);

            } else {
                toastr.error(res.message);
            }
        },

        error: function (xhr) {
            handleAjaxError(xhr);
        },

        complete: function () {
            setButtonLoading(btn, false);
        }
    });
}