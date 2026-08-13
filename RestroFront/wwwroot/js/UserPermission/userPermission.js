// wwwroot/js/userPermission.js
(function () {
    let roleDefaultIds = []; // populated after each GetAssigned call, used for diffing on Save

    function getAntiForgeryToken() {
        return $('input[name="__RequestVerificationToken"]').val();
    }

    function loadAssignedPermissions(userId, roleId) {
        $.get('/UserPermission/GetAssigned', { userId: userId, roleId: roleId }, function (data) {
            $('.perm-checkbox').prop('checked', false);

            data.roleDefaultIds.forEach(id => $('#perm_' + id).prop('checked', true));
            data.overrides.forEach(o => $('#perm_' + o.permissionId).prop('checked', o.isAllowed));

            roleDefaultIds = data.roleDefaultIds;
            $('#permissionGrid, #btnSave').show();
        });
    }

    function saveUserPermissions() {
        var userId = $('#userSelect').val();
        var overrides = [];

        $('.perm-checkbox').each(function () {
            var permId = parseInt($(this).val());
            var isChecked = $(this).is(':checked');
            var isDefault = roleDefaultIds.includes(permId);

            // only send a row when the checkbox disagrees with the role's default
            if (isChecked !== isDefault) {
                overrides.push({ permissionId: permId, isAllowed: isChecked });
            }
        });

        $.ajax({
            url: '/UserPermission/Assign',
            method: 'POST',
            contentType: 'application/json',
            headers: { 'RequestVerificationToken': getAntiForgeryToken() },
            data: JSON.stringify({ userId: userId, overrides: overrides }),
            success: function (res) {
                if (res.success) Toast.success('User permissions updated', 'success');
                else Toast.show('Failed to update', 'error');
            },
            error: function () {
                Toast.show('Something went wrong', 'error');
            }
        });
    }

    $(function () {
        $('#userSelect').on('change', function () {
            var userId = $(this).val();
            var roleId = $(this).find(':selected').data('role-id');

            if (!userId) { $('#permissionGrid, #btnSave').hide(); return; }
            loadAssignedPermissions(userId, roleId);
        });

        $('#btnSave').on('click', saveUserPermissions);
    });
})();