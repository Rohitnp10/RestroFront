function loadSupplierPurchaseById(id) {

    ajaxGet({
        url: getBaseUrl() + 'GetSupplierPurchaseById?SupplierPurchaseId=' + id,

        success: function (res) {

            if (!res.success) {
                toastr.error(res.message);
                return;
            }

            const data = res.data;

            // =========================
            // Hidden ID
            // =========================
            $('#SupplierPurchaseId').val(data.supplierPurchaseId);

            // =========================
            // TEXT / SELECT / DATE FIELDS
            // =========================
            $('input[name="PurchaseNumber"]').val(data.purchaseNumber ?? '');
            $('input[name="PurchaseDate"]').val(data.purchaseDate ? data.purchaseDate.split('T')[0] : '');
            $('select[name="SupplierId"]').val(data.supplierId ?? '');
            $('input[name="InvoiceNumber"]').val(data.invoiceNumber ?? '');
            $('#UpdateQuantity').val(data.quantity ?? 0);
            $('#UpdateUnitPrice').val(data.unitPrice ?? 0);
            $('#UpdateSubTotal').val(data.subTotal ?? 0);
            $('#UpdateDiscountAmount').val(data.discountAmount ?? 0);
            $('#UpdateTaxAmount').val(data.taxAmount ?? 0);
            $('#UpdateTotalAmount').val(data.totalAmount ?? 0);
            $('#UpdatePaidAmount').val(data.paidAmount ?? 0);
            $('#UpdateDueAmount').val(data.dueAmount ?? 0);
            $('select[name="PaymentMethod"]').val(data.paymentMethod ?? '');
            $('select[name="Status"]').val(data.status ?? '');
            $('textarea[name="Description"]').val(data.description ?? '');

            // =========================
            // ATTACHMENT (existing file link)
            // =========================
            if (data.attachmentPath) {
                $('#existingPurchaseAttachmentLink').html(
                    `<a href="${data.attachmentPath}" target="_blank">View current attachment</a>`
                );
            } else {
                $('#existingPurchaseAttachmentLink').html('');
            }

            // =========================
            // OPEN MODAL
            // =========================
            $('#updateSupplierPurchaseModal').modal('show');
        },

        error: function () {
            toastr.error("Failed to load data");
        }
    });
}

// Bind Supplier Purchase Details
$(document).on('click', '.editSupplierPurchase', function () {
    var supplierPurchaseId = $(this).data('supplier-purchase-id');
    loadSupplierPurchaseById(supplierPurchaseId);
});
