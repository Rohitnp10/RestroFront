//Bind Debtor Details 
$('.editDebtor').on('click', function () {
    var debtorId = $(this).data('debtor-id');
    loadDebtorById(debtorId);
})



function loadDebtorById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetDebtorById?DebtorId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            // =========================
            // Hidden ID
            // =========================
            $('#DebtorId').val(data.debtorId);

            // =========================
            // TEXT FIELDS
            // =========================
            $('input[name="Name"]').val(data.name ?? '');
            $('input[name="ContactNumber"]').val(data.contactNumber ?? '');
            $('input[name="BackupContactNumber"]').val(data.backupContactNumber ?? '');
            $('input[name="Email"]').val(data.email ?? '');
            $('input[name="Address"]').val(data.address ?? '');
            $('input[name="PanNumber"]').val(data.panNumber ?? '');
            $('input[name="DefaultDiscountPercentage"]').val(data.defaultDiscountPercentage ?? 0);

            // =========================
            // DATE FIELDS (IMPORTANT FIX)
            // =========================
            $('input[name="DateofBirth"]').val(formatDate(data.dateofBirth));
            $('input[name="AnniversaryDate"]').val(formatDate(data.anniversaryDate));

            // =========================
            // CHECKBOX
            // =========================
            // $('#AllowCredit').prop('checked', data.allowCredit === true);
            $('input[name="AllowCredit"]').prop('checked', data.allowCredit);

            // =========================
            // DEBTOR TYPE (RADIO)
            // =========================
            $('input[name="Type"][value="' + data.type + '"]').prop('checked', true);

            // =========================
            // SELECT (Club / Gold / Silver / Platinum)
            // (assuming you later bind a field like "MembershipType")
            // =========================
            if (data.membershipType != null) {
                $('select[name="MembershipType"]').val(data.membershipType);
            }

            // =========================
            // OPEN MODAL
            // =========================
            $('#updateCustomerModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}












$(document).ready(function () {

    $('#btnDebtorUpdate').click(function () {

        updateTable();
    });

});

function updateTable() {
    $('#btnDebtorUpdate').prop('disabled', true);

    const btn = $('#btnDebtorUpdate');

    if (!$('#UpdateDebtorForm').valid()) {

        const validator = $('#UpdateDebtorForm').validate();

        const messages = validator.errorList
            .map(x => x.message)
            .join('<br>');

        Toast.error(messages);

        return;
    }

    const form = document.getElementById('UpdateDebtorForm');

    const formData = new FormData(form);

    formData.append("UserId", userData.userId);
    formData.append("Mode", userData.mode);
    formData.append("BranchId", userData.branchId);

    ajaxPostWithFile({

        url: getBaseUrl() + 'Debtor/Edit',

        data: formData,

        success: function (res) {

            if (res.success) {

                toastr.success(res.message);

                setTimeout(() => {
                    window.location.href = getBaseUrl() + 'Debtor';
                }, 1000);

            } else {
                toastr.error(res.message);
            }
        },

        error: function (xhr) {
            handleAjaxError(xhr);
            $('#btnDebtorUpdate').prop('disabled', false);

        },

        complete: function () {
            setButtonLoading(btn, false);
            $('#btnDebtorUpdate').prop('disabled', false);

        }
    });
}