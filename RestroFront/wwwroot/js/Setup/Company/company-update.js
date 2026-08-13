$(document).ready(function () {

    $('#btnUpdate').click(function () {

        updateCompany();
    });

});

function updateCompany() {
    $('#btnUpdate').prop('disabled', true);

    const btn = $('#btnUpdate');

    const form = document.getElementById('CompanyForm');

    const formData = new FormData(form);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Company/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Company';
                }, 1000);
                $('#btnUpdate').prop('disabled', false);

            } else {
                toastr.error(res.message);
                $('#btnUpdate').prop('disabled', false);

            }
        },

        error: function (xhr) {
            handleAjaxError(xhr);
            $('#btnUpdate').prop('disabled', false);

        },

        complete: function () {
            setButtonLoading(btn, false);
        }
    });
}