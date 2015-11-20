//Initialises a basic DataTable on any tables with the sortable-table class.
$(document).ready(function() {
    ApplyDatatableStyling();
});

function ApplyDatatableStyling() {
    $.fn.dataTable.moment("DD/MM/YYYY");
    $(".sortable-table").dataTable({
        paging: false,
        searching: false,
        columnDefs: [
            { "targets": "dt-no-sort", "orderable": false }           
        ]
    });
}


