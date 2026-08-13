$(document).ready(function () {

    $('#btnUpdate').click(function () {

        updateTable();
    });

});


function updateTable() {
    $('#btnUpdate').prop('disabled', true);

    if (!$('#TableUpdateForm').valid()) {

        const validator = $('#TableUpdateForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnUpdate').prop('disabled', false);

        return;
    }

    var model = {

        TableId: $('#TableUpdateForm #TableId').val(),

        OutletId: $('#TableUpdateForm #UpdateOutletId').val(),

        Name: $('#TableUpdateForm #UpdateName').val(),

        Capacity: $('#TableUpdateForm #UpdateCapacity').val(),

        IsOccupied: $('#TableUpdateForm #UpdateIsOccupied').is(':checked'),

        Remarks: $('#TableUpdateForm #UpdateRemarks').val(),

        userId: userData.userId,

        mode: userData.mode,

        branchId: userData.branchId

    };


    $.ajax({

        url: getBaseUrl() + 'Table/Edit',

        type: 'POST',

        contentType: 'application/json',

        data: JSON.stringify(model),


        headers: {

            'RequestVerificationToken':
                $('input[name="__RequestVerificationToken"]').val()

        },


        success: function (res) {

            if (res.success) {
                Toast.success(res.message);

                setTimeout(function () {
                    window.location.href =
                        getBaseUrl() + 'Table';
                }, 1000);
                $('#btnUpdate').prop('disabled', false);

            }
            else {
                $('#btnUpdate').prop('disabled', false);

                Toast.error(res.message);
            }
        },

        error: function (xhr) {
            $('#btnUpdate').prop('disabled', false);

            handleAjaxError(xhr);
        }

    });

}