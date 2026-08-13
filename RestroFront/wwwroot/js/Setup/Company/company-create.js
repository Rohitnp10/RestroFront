$(document).ready(function () {

    $('#btnSave').on('click', function () {

        saveCompany();
    });

});

function saveCompany() {

    const btn = $('#btnSave');

    if (!$('#CompanyForm').valid()) {
        return;
    }

    const form = document.getElementById('CompanyForm');

    const formData = new FormData(form);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Company/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                toastr.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Company';

                }, 1000);
            }
            else {

                toastr.error(response.message);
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