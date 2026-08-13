(function () {
    $(document).on('click', '#btnOpenMenuImport', function () {
        $('#menuImportForm')[0].reset();
        $('#menuImportModal').modal('show');
    });

    $(document).on('submit', '#menuImportForm', function (e) {
        e.preventDefault();

        const fileInput = document.getElementById('menuImportFile');
        if (!fileInput.files.length) {
            toastr.warning('Please select a file');
            return;
        }

        const formData = new FormData();
        formData.append('file', fileInput.files[0]);

        formData.append("userId", userData.userId);
        formData.append("branchId", userData.branchId);

        const $btn = $('#btnMenuImportSubmit');
        setButtonLoading($btn, true);

        ajaxPostWithFile({
            url: getBaseUrl() + 'MenuImport/Import',
            data: formData,
            success: function (response) {
                setButtonLoading($btn, false);

                if (response.success) {
                    toastr.success(response.message);
                    $('#menuImportModal').modal('hide');
                    setTimeout(function () { location.reload(); }, 800);
                } else {
                    toastr.error(response.message);
                }
            },
            error: function (xhr) {
                setButtonLoading($btn, false);
                handleAjaxError(xhr);
            }
        });
    });
})();