(function () {

    GenericInfoModal.register('MenuHeader', {

        url: id => `${getBaseUrl()}MenuHeader/getMenuHeaderById?id=${id}`,

        title: d => d.title,

        fields: [
            { label: 'Menu Header Name', key: 'title' },
            { label: 'Description', key: 'description' }
        ]

    });

})();