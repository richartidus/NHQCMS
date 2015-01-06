//Initialises a basic DataTable on any tables with the sortable-table class.
$(document).ready(function () {
    $(".sortable-table").dataTable({
        paging: false,
        searching: false,
        columnDefs: [
            { targets: "dt-no-sort", orderable: false }
        ]
    });
});