$(".take-order").on('click', function () {
    let tableId = $(this).data('table-id');
    window.location.href = getBaseUrl() + 'Order/TakeOrderByTableId?TableId=' + tableId;
})


$(".outletfilter").on('click', function () {
    let OutletId = $(this).data('outlet-id');
    window.location.href = getBaseUrl() + 'Order/TakeOrder?OutletId=' + OutletId;
})