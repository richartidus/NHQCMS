//Initialises a basic DataTable on any tables with the sortable-table class.
$(document).ready(function() {
    ApplyDatatableStyling();
});

function ApplyDatatableStyling() {
    $.fn.dataTable.moment("DD/MM/YYYY");

    $(".sortable-table").dataTable({
        paging: true,
        displayLength: 100,
        searching: true,
        columnDefs: [
            { "targets": "dt-no-sort", "orderable": false }
        ]
    });

    var exportTable = $(".sortable-table-csv").DataTable({
        paging: true,
        displayLength: 100,
        searching: true,
        columnDefs: [
            { "targets": "dt-no-sort", "orderable": false }
        ],
        buttons: [
            {
                extend: 'csvHtml5',
                text: 'Export CSV',
                exportOptions: {
                    columns: ':not(.no-export)',
                    format: {
                        body: function (data, type, row) {
                            data = data.replace(/<br\s*\/?>/ig, '\n');
                            data = data.replace(/(<([^>]+)>)/ig, '');
                            return data.endsWith('\n') ? data.substring(0, data.length - 1) : data;
                        }
                    }
                }
            }
        ]
    });
    exportTable.buttons().container().appendTo($('.export-buttons'));
}


