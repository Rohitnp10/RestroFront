$(document).ready(function () {

    $('#btnUpdate').click(function () {

        updateMenuHeader();
    });

});

function updateMenuHeader() {
    $('#btnUpdate').prop('disabled', true);


    const btn = $('#btnUpdate');

    const form = document.getElementById('MenuHeaderForm');

    const formData = new FormData(form);

    ajaxPostWithFile({

        url: getBaseUrl() + 'MenuHeader/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                Toast.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'MenuHeader';
                }, 1000);

            } else {
                Toast.error(res.message);
                $('#btnUpdate').prop('disabled', false);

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