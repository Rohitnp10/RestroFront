$(document).ready(function () {

    $('#btnUpdateOutlet').click(function () {

        updateOutlet();

    });

});



function updateOutlet() {

    $('#btnUpdateOutlet').prop('disabled', true);

    const btn = $('#btnUpdateOutlet');

    if (!$('#OutletUpdateForm').valid()) {

        const validator = $('#OutletUpdateForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);
        $('#btnUpdateOutlet').prop('disabled', false);

        return;
    }

    var model = {


        OutletId: $('#OutletId').val(),


        Name: $('#OutletUpdateForm #UpdateOutletName').val(),


        Location: $('#OutletUpdateForm #UpdateOutletLocation').val(),


        PhoneNumber: $('#OutletUpdateForm #UpdateOutletPhone').val(),

        userId: userData.userId,

        mode: userData.mode,

        branchId: userData.branchId


    };



    $.ajax({


        url: getBaseUrl() + 'Outlet/Edit',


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


                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + 'Table';

                }, 1000);
                $('#btnUpdateOutlet').prop('disabled', false);



            } else {

                $('#btnUpdateOutlet').prop('disabled', false);

                Toast.error(res.message);


            }


        },



        error: function (xhr) {
            $('#btnUpdateOutlet').prop('disabled', false);

            handleAjaxError(xhr);

        },



        complete: function () {
            $('#btnUpdateOutlet').prop('disabled', false);

            setButtonLoading(btn, false);

        }


    });

}