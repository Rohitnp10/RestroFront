(function () {
    $(document).on("change", ".setting-toggle", function () {
        const $checkbox = $(this);
        const settingId = $checkbox.data("setting-id");
        const newValue = $checkbox.is(":checked") ? "true" : "false";

        // Prevent double toggling while the request is in flight
        $checkbox.prop("disabled", true);

        // ajaxPost({
        //     url: getBaseUrl() + "Setting/UpdateSetting",
        //     data: {
        //         settingId: settingId,
        //         value: newValue
        //     },
        //     success: function (response) {
        //         if (response.success) {
        //             toastr.success(response.message);
        //         } else {
        //             toastr.error(response.message);
        //             $checkbox.prop("checked", !$checkbox.is(":checked")); // revert on failure
        //         }
        //     },
        //     error: function (xhr) {
        //         handleAjaxError(xhr);
        //         $checkbox.prop("checked", !$checkbox.is(":checked")); // revert on failure
        //     },
        //     complete: function () {
        //         $checkbox.prop("disabled", false);
        //     }
        // });
        ajaxGet({
            url: getBaseUrl() + 'Setting/UpdateSetting?settingId=' + settingId +"&value=" + newValue,

            success: function (res) {

                if (res.success) {
                    if (res.success) {
                        Toast.success(res.message);
                        setTimeout(() => {
                            window.location.reload();
                        },500)
                    } else {
                        Toast.error(res.message);
                        $checkbox.prop("checked", !$checkbox.is(":checked")); // revert on failure
                        setTimeout(() => {
                            window.location.reload();
                        }, 500)
                    }

                } else {
                    Toast.error(res.message);
                    setTimeout(() => {
                        window.location.reload();
                    }, 500)
                }
            },

            error: function () {
                toastr.error("Failed to load data");
            }
        });
    });
})();