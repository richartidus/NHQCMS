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

    var _sectionHeaderXhr = null;

    var _agendaItemXhr = null;

    var _referenceXhr = null;

    var _actionXhr = null;

    var _actionItemXhr = null;

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        // Initialise AjaxPanels.
        _recordSectionHeaderAjaxPanel = new AjaxPanel($('#recordSectionHeaderPanel'), 'Sections');
        _recordAgendaItemAjaxPanel = new AjaxPanel($('#recordAgendaItemPanel'), 'Agenda Items');
        _recordReferenceAjaxPanel = new AjaxPanel($('#recordReferencePanel'), 'References');
        _recordActionAjaxPanel = new AjaxPanel($('#recordActionPanel'), 'Actions');
        _recordActionItemAjaxPanel = new AjaxPanel($('#recordActionItemPanel'), 'Action Items');

        this.addEventHandlers();

        // Load section header panel and preview.
        _editor.trigger('report:sectionHeaderChange');
        _editor.trigger('report:reportChange');
    }

    this.addEventHandlers = function() {
        _editor.on('report:reportChange', this.onReportChange);
        _editor.on('report:sectionHeaderChange', this.onSectionHeaderChange);
        _editor.on('report:sectionHeaderManage', this.onSectionHeaderManage);
        _editor.on('report:agendaItemChange', this.onAgendaItemChange);
        _editor.on('report:agendaItemManage', this.onAgendaItemManage);
        _editor.on('report:referenceChange', this.onReferenceChange);
        _editor.on('report:actionChange', this.onActionChange);
        _editor.on('report:actionItemChange', this.onActionItemChange);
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

        var sectionHeaderEndpoint = _editor.data('sectionHeaderEndpoint');
        _recordSectionHeaderAjaxPanel.setProcessingState();

        if (_sectionHeaderXhr != null) {
            _sectionHeaderXhr.abort();
            _sectionHeaderXhr = null;
        }

        // Start the AJAX request to update the panel.
        _sectionHeaderXhr = $.get(sectionHeaderEndpoint, _self.onLoadRecordSectionHeaderPanelAjaxSuccess);
    }

    this.onLoadRecordSectionHeaderPanelAjaxSuccess = function(response) {
        /// <summary>
        /// Callback method for when the AJAX request for the Record Section Header panel is successful.
        /// </summary>
        /// <param name="response" type="String">The data returned from the server.</param>

        _recordSectionHeaderAjaxPanel.setPanelHtml(response);
    }

    this.onSectionHeaderManage = function (event) {
        var sectionHeaderRow = $(event.target).closest('tr');
        var sectionHeaderId = sectionHeaderRow.data('sectionHeaderId');
        var sectionHeaderName = sectionHeaderRow.children('.section-header-name').text();

        var stopManagingButton = $('<button/>')
            .addClass('btn btn-primary')
            .text('Stop Managing')
            .click(function() {
                $(this).trigger('report:sectionHeaderChange');
                _recordAgendaItemAjaxPanel.hidePanel();
                _recordReferenceAjaxPanel.hidePanel();
                _recordActionAjaxPanel.hidePanel();
                _recordActionItemAjaxPanel.hidePanel();
            });

        var stopManagingFooter = $('<div/>')
            .addClass('panel-footer')
            .append(stopManagingButton);

        var stopManagingBody = $('<div/>')
            .addClass('panel-body')
            .html('Managing <strong>' + sectionHeaderName + '</strong>.');

        _recordSectionHeaderAjaxPanel.clearPanel();
        
        var panelHtml = _recordSectionHeaderAjaxPanel.createHeadingObject()
            .add(stopManagingBody)
            .add(stopManagingFooter);

        _recordSectionHeaderAjaxPanel.setPanelHtml(panelHtml);

        $('#reportEditor').trigger('report:agendaItemChange', sectionHeaderId);
    }

    this.onAgendaItemChange = function (event, sectionHeaderId) {
        /// <summary>Populates the Record Agenda Item partial panel.</summary>
        /// <remarks>Event must be fired using .trigger("report:agendaItemChange", [ sectionHeaderId ]).</remarks>

        if (sectionHeaderId === undefined) {
            throw new Error('Undefined sectionHeaderId.');
        }

        var agendaItemEndpoint = _editor.data('agendaItemEndpoint');

        // Display the panel and show a processing indicator for the user.
        _recordAgendaItemAjaxPanel.showPanel();
        _recordAgendaItemAjaxPanel.setProcessingState();

        _recordReferenceAjaxPanel.hidePanel();
        _recordActionAjaxPanel.hidePanel();
        _recordActionItemAjaxPanel.hidePanel();

        var requestData = {
            // Get the currently selected Record Section Header ID from the dropdown.
            recordSectionHeaderId: sectionHeaderId
        }

        if (_agendaItemXhr != null) {
            _agendaItemXhr.abort();
            _agendaItemXhr = null;
        }

        // Start the AJAX request to update the panel.
        _agendaItemXhr = $.get(agendaItemEndpoint, requestData, _self.onLoadRecordAgendaItemPanelAjaxSuccess);
    }

    this.onLoadRecordAgendaItemPanelAjaxSuccess = function(response) {
        /// <summary>
        /// Callback method for when the AJAX request for the Record Agenda Item panel is successful.
        /// </summary>
        /// <param name="response" type="String">The data returned from the server.</param>

        _recordAgendaItemAjaxPanel.setPanelHtml(response);
    }

    this.onAgendaItemManage = function (event) {
        var agendaItemRow = $(event.target).closest('tr');
        var agendaItemId = agendaItemRow.data('agendaItemId');
        var agendaItemName = agendaItemRow.children('.agenda-item-name').text();

        var agendaItemTBody = agendaItemRow.closest('tbody');
        var sectionHeaderId = agendaItemTBody.data('sectionHeaderId');

        var stopManagingButton = $('<button/>')
            .addClass('btn btn-primary')
            .text('Stop Managing')
            .data('sectionHeaderId', sectionHeaderId)
            .click(function () {
                $(this).trigger('report:agendaItemChange', $(this).data('sectionHeaderId'));
                _recordReferenceAjaxPanel.hidePanel();
                _recordActionAjaxPanel.hidePanel();
                _recordActionItemAjaxPanel.hidePanel();
            });

        var stopManagingFooter = $('<div/>')
            .addClass('panel-footer')
            .append(stopManagingButton);

        var stopManagingBody = $('<div/>')
            .addClass('panel-body')
            .html('Managing <strong>' + agendaItemName + '</strong>.');

        _recordAgendaItemAjaxPanel.clearPanel();

        var panelHtml = _recordAgendaItemAjaxPanel.createHeadingObject()
            .add(stopManagingBody)
            .add(stopManagingFooter);

        _recordAgendaItemAjaxPanel.setPanelHtml(panelHtml);

        $('#reportEditor').trigger('report:referenceChange', agendaItemId);
        $('#reportEditor').trigger('report:actionChange', agendaItemId);
        $('#reportEditor').trigger('report:actionItemChange', agendaItemId);
    }

    this.onReferenceChange = function(event, agendaItemId) {
        /// <summary>Populates the Record References partial panel.</summary>

        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var referenceEndpoint = _editor.data('referenceEndpoint');

        // Display the panel and show a processing indicator for the user.
        _recordReferenceAjaxPanel.showPanel();
        _recordReferenceAjaxPanel.setProcessingState();

        var requestData = {
            // Get the currently selected Agenda Item ID from the dropdown.
            recordAgendaItemId: agendaItemId
        }

        if (_referenceXhr != null) {
            _referenceXhr.abort();
            _referenceXhr = null;
        }

        // Start the AJAX request to update the panel.
        _referenceXhr = $.get(referenceEndpoint, requestData, _self.onLoadRecordReferencePanelAjaxSuccess);
    }

    this.onLoadRecordReferencePanelAjaxSuccess = function(response) {
        /// <summary>
        /// Callback method for when the AJAX request for the Record References panel is successful.
        /// </summary>
        /// <param name="response" type="String">The data returned from the server.</param>

        _recordReferenceAjaxPanel.setPanelHtml(response);
    }

    this.onActionChange = function(event, agendaItemId) {
        /// <summary>Populates the Record Actions partial panel.</summary>

        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var actionEndpoint = _editor.data('actionEndpoint');

        // Display the panel and show a processing indicator for the user.
        _recordActionAjaxPanel.showPanel();
        _recordActionAjaxPanel.setProcessingState();

        var requestData = {
            // Get the currently selected Agenda Item ID from the dropdown.
            recordAgendaItemId: agendaItemId
        }

        if (_actionXhr != null) {
            _actionXhr.abort();
            _actionXhr = null;
        }

        // Start the AJAX request to update the panel.
        _actionXhr = $.get(actionEndpoint, requestData, _self.onLoadRecordActionPanelAjaxSuccess);
    }

    this.onLoadRecordActionPanelAjaxSuccess = function(response) {
        /// <summary>
        /// Callback method for when the AJAX request for the Record Action panel is successful.
        /// </summary>
        /// <param name="response" type="String">The data returned from the server.</param>

        _recordActionAjaxPanel.setPanelHtml(response);
    }

    this.onActionItemChange = function(event, agendaItemId) {
        /// <summary>Populates the Record Action Items partial panel.</summary>

        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var actionItemEndpoint = _editor.data('actionItemEndpoint');

        // Display the panel and show a processing indicator for the user.
        _recordActionItemAjaxPanel.showPanel();
        _recordActionItemAjaxPanel.setProcessingState();

        var requestData = {
            // Get the currently selected Agenda Item ID from the dropdown.
            recordAgendaItemId: agendaItemId
        }

        if (_actionItemXhr != null) {
            _actionItemXhr.abort();
            _actionItemXhr = null;
        }

        // Start the AJAX request to update the panel.
        _actionItemXhr = $.get(actionItemEndpoint, requestData, _self.onLoadRecordActionItemPanelAjaxSuccess);
    }

    this.onLoadRecordActionItemPanelAjaxSuccess = function(response) {
        /// <summary>
        /// Callback method for when the AJAX request for the Record Action Item panel is successful.
        /// </summary>
        /// <param name="response" type="String">The data returned from the server.</param>

        _recordActionItemAjaxPanel.setPanelHtml(response);
    }
}