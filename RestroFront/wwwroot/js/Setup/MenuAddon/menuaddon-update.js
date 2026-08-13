$(document).ready(function () {

    $('#UpdatebtnAddonSave').on('click', function () {

        updateAddon();
    });

});


function updateAddon() {
    $('#UpdatebtnAddonSave').prop('disabled', true);

    const btn = $('#UpdatebtnAddonSave');


    let model = {

        MenuAddonId: $("#UpdateMenuAddonId").val(),

        Name: $("#UpdateAddonName").val(),

        Price: $("#UpdateAddonPrice").val(),

        userId: userData.userId,

        branchId: userData.branchId
    };


    if (!model.Name) {

        toastr.error("Addon name is required");
        return;
    }


    setButtonLoading(btn, true);


    $.ajax({

        url: getBaseUrl() + "MenuAddon/Edit",

        type: "POST",

        contentType: "application/json",

        data: JSON.stringify(model),

        headers: {
            "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (response) {


            if (response.success) {

                toastr.success(response.message);


                setTimeout(() => {

                    window.location.href =
                        getBaseUrl() + "Menu";

                }, 1000);

            }
            else {

                toastr.error(response.message);
                $('#UpdatebtnAddonSave').prop('disabled', false);

            }

        },

        error: function (xhr) {

            handleAjaxError(xhr);
            $('#UpdatebtnAddonSave').prop('disabled', false);

        },

        complete: function () {

            setButtonLoading(btn, false);
        }

    });

}