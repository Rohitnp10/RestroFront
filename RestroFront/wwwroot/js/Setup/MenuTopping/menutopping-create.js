$(document).ready(function () {

    $('#btnToppingSave').on('click', function () {

        saveTopping();
    });

});

function saveTopping() {

    const btn = $('#btnToppingSave');
    $('#btnToppingSave').prop('disabled', true);

    if (!$('#ToppingForm').valid()) {

        const validator = $('#ToppingForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnToppingSave').prop('disabled', false);

        return;
    }


    if (!$('#ToppingForm').valid()) {
        $('#btnToppingSave').prop('disabled', false);

        return;
    }

    const form = document.getElementById('ToppingForm');

    const formData = new FormData(form);


    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    setButtonLoading(btn, true);

    ajaxPostWithFile({

        url: getBaseUrl() + 'MenuTopping/Create',

        data: formData,

        success: function (response) {

            if (response.success) {

                Toast.success(response.message);

                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Menu';

                }, 1000);
                $('#btnToppingSave').prop('disabled', false);

            }
            else {
                $('#btnToppingSave').prop('disabled', false);

                Toast.error(response.message);
            }
        },

        error: function (xhr) {
            $('#btnToppingSave').prop('disabled', false);

            handleAjaxError(xhr);
        },

        complete: function () {
            $('#btnToppingSave').prop('disabled', false);

            setButtonLoading(btn, false);
        }
    });
}