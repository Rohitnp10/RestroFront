function ajaxPostWithFile(options) {

    $.ajax({

        url: options.url,

        type: 'POST',

        data: options.data,

        processData: false,

        contentType: false,

        headers: {
            'RequestVerificationToken':
                $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (response) {

            if (options.success) {
                options.success(response);
            }
        },

        error: function (xhr) {

            if (options.error) {
                options.error(xhr);
            }
        },

        complete: function () {

            if (options.complete) {
                options.complete();
            }
        }
    });
}


function ajaxPostJson(options) {

    $.ajax({

        url: options.url,

        type: 'POST',

        contentType: 'application/json',

        data: JSON.stringify(options.data),

        headers: {
            'RequestVerificationToken':
                $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (response) {

            if (options.success) {
                options.success(response);
            }
        },

        error: function (xhr) {

            if (options.error) {
                options.error(xhr);
            }
        },

        complete: function () {

            if (options.complete) {
                options.complete();
            }
        }
    });
}



function ajaxGet(options) {

    $.ajax({

        url: options.url,

        type: 'GET',

        data: options.data,

        headers: {
            'RequestVerificationToken':
                $('input[name="__RequestVerificationToken"]').val()
        },

        success: function (response) {

            if (options.success) {
                options.success(response);
            }
        },

        error: function (xhr) {

            if (options.error) {
                options.error(xhr);
            }
        },

        complete: function () {

            if (options.complete) {
                options.complete();
            }
        }
    });
}


function ajaxPost(options) {

    const token = $('input[name="__RequestVerificationToken"]').val();

    $.ajax({
        url: options.url,
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        data: JSON.stringify(options.data),

        headers: {
            'RequestVerificationToken': token
        },

        beforeSend: function () {
            if (typeof options.beforeSend === 'function') {
                options.beforeSend();
            }
        },

        success: function (response) {
            if (typeof options.success === 'function') {
                options.success(response);
            }
        },

        error: function (xhr, status, error) {
            if (typeof options.error === 'function') {
                options.error(xhr, status, error);
            }
        },

        complete: function () {
            if (typeof options.complete === 'function') {
                options.complete();
            }
        }
    });
}