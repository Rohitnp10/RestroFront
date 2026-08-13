$(function () {

    $('#importForm').on('submit', function (e) {
        e.preventDefault();
        $('#importForm').prop('disabled', true);

        var fileInput = document.getElementById('excelFile');
        if (!fileInput.files.length) {
            toastr.error('Please select a file.');
            return;
        }

        var formData = new FormData();
        formData.append('file', fileInput.files[0]);

        var $btn = $('#btnImportSubmit');
        Loader.show("Saving...");     

        ajaxPostWithFile({
            url: '/MaterializedViewMigrationData/Import',
            data: formData,
            beforeSend: function () {
                $btn.prop('disabled', true)
                    .html('<span class="spinner-border spinner-border-sm"></span> Uploading...');
            },
            success: function (response) {
                if (response.success) {
                    Toast.success(response.message);
                    $('#importModal').modal('hide');
                    setTimeout(function () { location.reload(); }, 800);
                    Loader.hide();    
                    $('#importForm').prop('disabled', false);


                } else {
                    Toast.warning(response.message || 'Import completed with issues.');
                    Loader.hide();     
                    $('#importForm').prop('disabled', false);


                    if (response.errors && response.errors.length) {
                        var $errBox = $('#importErrors');
                        $errBox.removeClass('d-none').html(
                            response.errors.map(function (e) {
                                return '<div>' + e + '</div>';
                            }).join('')
                        );
                    }
                }
            },
            error: function () {
                Toast.error('Upload failed. Please try again.');
                $('#importForm').prop('disabled', false);

                Loader.hide();     

            },
            complete: function () {
                $btn.prop('disabled', false).html('<i class="bi bi-upload"></i> Upload');
                Loader.hide();     
                $('#importForm').prop('disabled', false);


            }
        });
    });

});