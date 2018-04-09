'use strict';

(function ($) {
    $.fn.dataTable.multiSelectDatatable = function (dataTable, customOptions) {
        /// <summary>Initialize the multi select datatable plugin.</summary>
        /// <param name="dataTable" type="Object">jQuery data table object.</param>
        /// <param name="options" type="Object">The options for the plugin.</param>
        /// <returns type="Object">An instance of the plugin.</returns>

        var multiSelectDatatable = $(this);
        var options = $.extend({}, $.fn.dataTable.multiSelectDatatable.defaults, customOptions);
        multiSelectDatatable.DataTable = dataTable;

        multiSelectDatatable.OnSelectCheckboxChange = function () {
            /// <summary> Maintain the select-all checkbox state.</summary>

            if (multiSelectDatatable.AllCheckBoxesChecked() === false) {
                $(options.headerCheckboxSelector).prop("checked", false);
            }
        }

        multiSelectDatatable.SelectAllCheckBoxes = function () {
            /// <summary>On clicking of the select all checkbox, check all of the checkboxes visible.</summary>

            var checkboxes = multiSelectDatatable.GetAllCheckBoxes();
            checkboxes.prop("checked", this.checked);
        }

        multiSelectDatatable.GetAllCheckBoxes = function () {
            /// <summary>Retrieve all of the checkboxes within the datatable.</summary>
            /// <returns type="Array" elementType="Object">The checkboxes within the datatable.</returns>

            var rows = multiSelectDatatable.DataTable.rows({ "search": "applied" }).nodes();
            return $(options.rowCheckboxSelector, rows);
        }

        multiSelectDatatable.AllCheckBoxesChecked = function () {
            /// <summary>Returns a boolean value as to whether all of the datatable checkboxes are checked.</summary>
            /// <returns type="Boolean">Value as to whether all of the datatable checkboxes are checked.</returns>

            var checkboxes = multiSelectDatatable.GetAllCheckBoxes();
            var unselectedCheckboxes = $.grep(checkboxes, function (checkbox, index) {
                return $(checkbox).prop("checked") === false;
            });

            return !unselectedCheckboxes;
        }

        $(options.headerCheckboxSelector).click(multiSelectDatatable.SelectAllCheckBoxes);
        $(options.rowCheckboxSelector).change(multiSelectDatatable.OnSelectCheckboxChange);

        return multiSelectDatatable;
    }

    // Declares the defaults for the plugin.
    $.fn.dataTable.multiSelectDatatable.defaults = {

        headerCheckboxSelector: ".select-checkbox-all",
        rowCheckboxSelector: ".select-checkbox"
    }
})(jQuery);
