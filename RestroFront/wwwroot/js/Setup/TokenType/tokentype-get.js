let tokensData = [];




$(document).on("click", ".listtokens", function () {

    ajaxGet({
        url: getBaseUrl() + "GetAllTokenTypes",
        success: function (res) {

            renderDrawer(
                "Tokens List",
                res.data.items || [],
                "token"
            );
        }
    });

});






function loadTokenById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetTokenById?TokenTypeId=' + id,

        success: function (res) {

            if (res.success) {
                const data = res.data;
                $("#UpdateTokenTypeId").val(data.tokenTypeId);
                $("#UpdateTokenTypeName").val(data.name);
                $("#UpdateTokenTypeAlias").val(data.alias);
                $("#UpdateTokenTypeDescription").val(data.description);


            } else {
                toastr.error(res.message);
            }
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

