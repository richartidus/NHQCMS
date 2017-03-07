'use strict';
function ReportEditor(editor) {
    /// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    /// <field name="_recordSectionHeaderAjaxPanel" type="Object">AjaxPanel for the Record Section Header panel.</field>
    var _recordSectionHeaderAjaxPanel;

    /// <field name="_recordAgendaItemAjaxPanel" type="Object">AjaxPanel for the Record Agenda Item panel.</field>
    var _recordAgendaItemAjaxPanel;

    /// <field name="_recordReferenceAjaxPanel" type="Object">AjaxPanel for the Record References panel.</field>
    var _recordReferenceAjaxPanel;

    /// <field name="_recordActionAjaxPanel" type="Object">AjaxPanel for the Record Actions panel.</field>
    var _recordActionAjaxPanel;

    /// <field name="_recordActionItemAjaxPanel" type="Object">AjaxPanel for the Record Action Items panel.</field>
    var _recordActionItemAjaxPanel;

    var _previewXhr = null;

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        // Initialise variables and events.
        this.initialiseAjaxPanels();
        this.addEventHandlers();

        // Load section header panel and preview.
        _editor.trigger('report:sectionHeaderChange');
        _editor.trigger('report:reportChange');
    }

    this.initialiseAjaxPanels = function() {
        /// <summary>Initialise AjaxPanel variables.</summary>

        _recordSectionHeaderAjaxPanel = new AjaxPanel($('#recordSectionHeaderPanel'), 'Sections', _editor.data('sectionHeaderEndpoint'));
        _recordAgendaItemAjaxPanel = new AjaxPanel($('#recordAgendaItemPanel'), 'Agenda Items', _editor.data('agendaItemEndpoint'));
        _recordReferenceAjaxPanel = new AjaxPanel($('#recordReferencePanel'), 'References', _editor.data('referenceEndpoint'));
        _recordActionAjaxPanel = new AjaxPanel($('#recordActionPanel'), 'Actions', _editor.data('actionEndpoint'));
        _recordActionItemAjaxPanel = new AjaxPanel($('#recordActionItemPanel'), 'Action Items', _editor.data('actionItemEndpoint'));
    }

    this.addEventHandlers = function () {
        /// <summary>Add event handlers to the editor.</summary>

        _editor.on('report:reportChange', this.onReportChange);
        _editor.on('report:sectionHeaderChange', this.onSectionHeaderChange);
        _editor.on('report:sectionHeaderManage', this.onSectionHeaderManage);
        _editor.on('report:agendaItemChange', this.onAgendaItemChange);
        _editor.on('report:agendaItemManage', this.onAgendaItemManage);
        _editor.on('report:referenceChange', this.onReferenceChange);
        _editor.on('report:actionChange', this.onActionChange);
        _editor.on('report:actionItemChange', this.onActionItemChange);

        _editor.find('.managing-section-close').click(function () {
            $('.managing-section').addClass('hide');
            $('.managing-agenda-item').addClass('hide');

            _recordSectionHeaderAjaxPanel.showPanel();
            _recordAgendaItemAjaxPanel.hidePanel();
            _self.hideAgendaItemElementPanels();
        });

        _editor.find('.managing-agenda-item-close').click(function () {
            $('.managing-agenda-item').addClass('hide');

            _recordAgendaItemAjaxPanel.showPanel();
            _self.hideAgendaItemElementPanels();
        });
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

    this.onSectionHeaderChange = function() {
        /// <summary>Populates the Record Section Header partial panel.</summary>

        _recordSectionHeaderAjaxPanel.loadPanel();
    }

    this.onSectionHeaderManage = function (event) {
        var sectionHeaderRow = $(event.target).closest('tr');
        var sectionHeaderId = sectionHeaderRow.data('sectionHeaderId');
        var sectionHeaderName = sectionHeaderRow.children('.section-header-name').text();

        $('.managing-section-name').text(sectionHeaderName);
        $('.managing-section').removeClass('hide');

        _recordSectionHeaderAjaxPanel.hidePanel();

        $('#reportEditor').trigger('report:agendaItemChange', sectionHeaderId);
    }

    this.onAgendaItemChange = function (event, sectionHeaderId) {
        /// <summary>Populates the Record Agenda Item partial panel.</summary>
        /// <remarks>Event must be fired using .trigger("report:agendaItemChange", [ sectionHeaderId ]).</remarks>

        if (sectionHeaderId === undefined) {
            throw new Error('Undefined sectionHeaderId.');
        }

        _self.hideAgendaItemElementPanels();

        var requestData = {
            // Get the currently selected Record Section Header ID from the dropdown.
            recordSectionHeaderId: sectionHeaderId
        }
        _recordAgendaItemAjaxPanel.loadPanel(requestData);
    }

    this.onAgendaItemManage = function (event) {
        var agendaItemRow = $(event.target).closest('tr');
        var agendaItemId = agendaItemRow.data('agendaItemId');
        var agendaItemName = agendaItemRow.children('.agenda-item-name').text();

        $('.managing-agenda-item-name').text(agendaItemName);
        $('.managing-agenda-item').removeClass('hide');

        _recordAgendaItemAjaxPanel.hidePanel();

        $('#reportEditor').trigger('report:referenceChange', agendaItemId);
        $('#reportEditor').trigger('report:actionChange', agendaItemId);
        $('#reportEditor').trigger('report:actionItemChange', agendaItemId);
    }

    this.onReferenceChange = function(event, agendaItemId) {
        /// <summary>Populates the Record References partial panel.</summary>

        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var requestData = {
            // Get the currently selected Agenda Item ID from the dropdown.
            recordAgendaItemId: agendaItemId
        }
        _recordReferenceAjaxPanel.loadPanel(requestData);
    }

    this.onActionChange = function(event, agendaItemId) {
        /// <summary>Populates the Record Actions partial panel.</summary>

        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var requestData = {
            // Get the currently selected Agenda Item ID from the dropdown.
            recordAgendaItemId: agendaItemId
        }
        _recordActionAjaxPanel.loadPanel(requestData);
    }

    this.onActionItemChange = function(event, agendaItemId) {
        /// <summary>Populates the Record Action Items partial panel.</summary>

        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var requestData = {
            // Get the currently selected Agenda Item ID from the dropdown.
            recordAgendaItemId: agendaItemId
        }
        _recordActionItemAjaxPanel.loadPanel(requestData);
    }

    this.hideAgendaItemElementPanels = function() {
        /// <summary>Hides panels for agenda item elements (references, actions and action items).</summary>

        _recordReferenceAjaxPanel.hidePanel();
        _recordActionAjaxPanel.hidePanel();
        _recordActionItemAjaxPanel.hidePanel();
    }
}