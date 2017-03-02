'use strict';
function ReportEditor(editor) {
    /// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    var _previewXhr = null;

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        this.addEventHandlers();
    }

    this.addEventHandlers = function() {
        _editor.on('report:reportChange', this.onReportChange);
    }
    
    this.onReportChange = function () {
        var previewEndpoint = _editor.data('previewEndpoint');

        if (_previewXhr != null) {
            _previewXhr.abort();
            _previewXhr = null;
        }

        $('#previewWindow').html('<span><i class="fa fa-spinner fa-spin"></i> Processing...</span>');

        _previewXhr = $.get(previewEndpoint, function (response) {
            $('#previewWindow').empty().append(response);
        });
    }
}