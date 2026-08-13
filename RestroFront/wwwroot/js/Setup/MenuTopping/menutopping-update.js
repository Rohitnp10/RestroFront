$(document).ready(function () {

    $('#UpdatebtnToppingSave').on('click', function () {

        updateTopping();

    });

});


function updateTopping() {

    $('#UpdatebtnToppingSave').prop('disabled', true);

    const btn = $('#UpdatebtnToppingSave');


    let model = {


        MenuToppingId: $("#UpdateMenuToppingId").val(),

        Name: $("#UpdateToppingName").val(),

        Price: $("#UpdateToppingPrice").val(),

        userId: userData.userId,

        mode: userData.mode,

        branchId: userData.branchId

    };



    if (!model.Name) {
        $('#UpdatebtnToppingSave').prop('disabled', false);

        toastr.error("Topping name is required");
        return;
    }



    setButtonLoading(btn, true);



    $.ajax({


        url: getBaseUrl() + "MenuTopping/Edit",


        type: "POST",


        contentType: "application/json",


        data: JSON.stringify(model),

        headers: {
            "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
        },


        success: function (response) {


            if (response.success) {


                Toast.success(response.message);


                setTimeout(() => {


                    window.location.href =
                        getBaseUrl() + "Menu";


                }, 1000);

                $('#UpdatebtnToppingSave').prop('disabled', false);

            }
            else {

                $('#UpdatebtnToppingSave').prop('disabled', false);

                Toast.error(response.message);

            }

        },


        error: function (xhr) {

            $('#UpdatebtnToppingSave').prop('disabled', false);

            handleAjaxError(xhr);

        },


        complete: function () {

            $('#UpdatebtnToppingSave').prop('disabled', false);

            setButtonLoading(btn, false);

        }


    });


}