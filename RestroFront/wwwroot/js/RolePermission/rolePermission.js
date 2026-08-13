// wwwroot/js/rolePermission.js

(function () {
    let roleDefaultIds = []; // not needed here, but keeping shape consistent for role page

    function getAntiForgeryToken() {
        return $('input[name="__RequestVerificationToken"]').val();
    }

    function loadAssignedPermissions(roleId) {
        $.get('/RolePermission/GetAssigned', { roleId: roleId }, function (assignedIds) {
            $('.perm-checkbox').prop('checked', false);
            assignedIds.forEach(id => $('#perm_' + id).prop('checked', true));
            $('#permissionGrid, #btnSave').show();
        });
    }

    function saveRolePermissions() {
        var roleId = $('#roleSelect').val();
        var permissionIds = $('.perm-checkbox:checked').map(function () {
            return parseInt($(this).val());
        }).get();

        $.ajax({
            url: '/RolePermission/Assign',
            method: 'POST',
            contentType: 'application/json',
            headers: { 'RequestVerificationToken': getAntiForgeryToken() },
            data: JSON.stringify({ roleId: parseInt(roleId), permissionIds: permissionIds }),
            success: function (res) {
                if (res.success) Toast.show('Permissions updated', 'success');
                else Toast.show('Failed to update', 'error');
            },
            error: function () {
                Toast.show('Something went wrong', 'error');
            }
        });
    }

    $(function () {
        $('#roleSelect').on('change', function () {
            var roleId = $(this).val();
            if (!roleId) { $('#permissionGrid, #btnSave').hide(); return; }
            loadAssignedPermissions(roleId);
        });

        $('#btnSave').on('click', saveRolePermissions);
    });
})();