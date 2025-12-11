'use strict';
var AjaxPanel, ajaxHelpers;

function ReportEditor(editor) {
    /// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    /// <field name="_sectionHeaderAjaxPanel" type="Object">AjaxPanel for the Section Header panel.</field>
    var _sectionHeaderAjaxPanel;

    /// <field name="_agendaItemAjaxPanel" type="Object">AjaxPanel for the Agenda Item panel.</field>
    var _agendaItemAjaxPanel;

    /// <field name="_referenceAjaxPanel" type="Object">AjaxPanel for the References panel.</field>
    var _referenceAjaxPanel;

    /// <field name="_actionAjaxPanel" type="Object">AjaxPanel for the Actions panel.</field>
    var _actionAjaxPanel;

    /// <field name="_actionItemAjaxPanel" type="Object">AjaxPanel for the Action Items panel.</field>
    var _actionItemAjaxPanel;

    /// <field name="_previewXhr" type="Object">XHR request to load the report preview.</field>
    var _previewXhr = null;

    /// <field name="_parentSection" type="Object">Object to store the section anchor that was selected.</field>
    var _parentSection = null;
    var _parentAgendaItem = null;
    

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

        _sectionHeaderAjaxPanel = new AjaxPanel($('#sectionHeaderPanel'), 'Sections', _editor.data('sectionHeaderEndpoint'));
        _agendaItemAjaxPanel = new AjaxPanel($('#agendaItemPanel'), 'Agenda Items', _editor.data('agendaItemEndpoint'));
        _referenceAjaxPanel = new AjaxPanel($('#referencePanel'), 'References', _editor.data('referenceEndpoint'));
        _actionAjaxPanel = new AjaxPanel($('#actionPanel'), 'Actions', _editor.data('actionEndpoint'));
        _actionItemAjaxPanel = new AjaxPanel($('#actionItemPanel'), 'Action Items', _editor.data('actionItemEndpoint'));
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

        _editor.find('.managing-section-close').click(this.onSectionHeaderClose);
        _editor.find('.managing-agenda-item-close').click(this.onAgendaItemClose);
    }

    this.onSectionHeaderClose = function() {
        /// <summary>Event handler for when a section header stops being managed.</summary>

        // Hide managing breadcrumbs.
        $('.managing-section').addClass('hide');
        $('.managing-agenda-item').addClass('hide');

        // Scroll the preview window back to the top.
        $('#previewWindow').scrollTop(0);

        // Show/hide relevant panels.
        _sectionHeaderAjaxPanel.showPanel();
        _agendaItemAjaxPanel.hidePanel();
        _self.hideAgendaItemElementPanels();

        // Reset the parent section.
        _parentSection = null;
    }

    this.onAgendaItemClose = function () {
        /// <summary>Event handler for when an agenda item stops being managed.</summary>

        // Hide agenda item managing breadcrumb.
        $('.managing-agenda-item').addClass('hide');

        // Show/hide relevant panels.
        _agendaItemAjaxPanel.showPanel();
        _self.hideAgendaItemElementPanels();

        // Move the preview panel back to the top level section.
        //window.location.hash = _parentSection;
        //bringAnchorIntoView(_parentSection)
        _parentAgendaItem = null;
    }

    this.onReportChange = function () {
        /// <summary>Event handler for when the content of a report has changed.</summary>

        var previewEndpoint = _editor.data('previewEndpoint');

        // If already loading a preview, abort it.
        if (_previewXhr != null) {
            _previewXhr.abort();
            _previewXhr = null;
        }

        $('#previewWindow').html(ajaxHelpers.getProcessingSpan());

        _previewXhr = $.get(previewEndpoint, function (response) {
            $('#previewWindow').empty().append(response);
        });
        bringParentIntoView(_parentSection, _parentAgendaItem);
    }

    this.onSectionHeaderChange = function() {
        /// <summary>Populates the Section Header partial panel.</summary>

        // Load the panel from the server.
        _sectionHeaderAjaxPanel.loadPanel();
    }

    this.onSectionHeaderManage = function (event) {
        /// <summary>Event handler for when a section header is selected to be managed.</summary>
        /// <param name="event">Details of the event being handled.</param>

        var sectionHeaderRow = $(event.target).closest('tr');
        var sectionHeaderId = sectionHeaderRow.data('sectionHeaderId');
        var sectionHeaderName = sectionHeaderRow.children('.section-header-name').text();
        var sectionHeaderScrollAnchor = 'preview-S-' + sectionHeaderId;

        $('.managing-section-name').text(sectionHeaderName);
        $('.managing-section').removeClass('hide');

        _sectionHeaderAjaxPanel.hidePanel();

        $('#reportEditor').trigger('report:agendaItemChange', sectionHeaderId);

        //window.location.hash = sectionHeaderScrollAnchor;
        //bringAnchorIntoView(sectionHeaderScrollAnchor);
        _parentSection = sectionHeaderScrollAnchor;
        bringParentIntoView(_parentSection, _parentAgendaItem);
    }

    this.onAgendaItemChange = function (event, sectionHeaderId) {
        /// <summary>Populates the Agenda Item partial panel.</summary>
        /// <param name="event">Details of the event being raised.</param>
        /// <param name="sectionHeaderId">ID of the section header currently being managed.</param>
        /// <remarks>Event must be fired using .trigger("report:agendaItemChange", [ sectionHeaderId ]).</remarks>

        // Ensure a section header ID was passed when the event was triggered.
        if (sectionHeaderId === undefined) {
            throw new Error('Undefined sectionHeaderId.');
        }

        var scrollAnchor = 'preview-S-' + sectionHeaderId;

        // Load the panel from the server.
        var requestData = {
            sectionHeaderId: sectionHeaderId
        }
        _agendaItemAjaxPanel.loadPanel(requestData);
        //window.location.hash = scrollAnchor;
        //bringAnchorIntoView(scrollAnchor);
        bringParentIntoView(_parentSection, _parentAgendaItem);
    }

    this.onAgendaItemManage = function (event) {
        /// <summary>Event handler for when an agenda item is selected to be managed.</summary>
        /// <param name="event">Details of the event being handled.</param>

        var agendaItemRow = $(event.target).closest('tr');
        var agendaItemId = agendaItemRow.data('agenda-item-id');
        var agendaItemName = agendaItemRow.children('.agenda-item-name').text();
        _parentAgendaItem = "preview-I-" + agendaItemId;

        $('.managing-agenda-item-name').text(agendaItemName);
        $('.managing-agenda-item').removeClass('hide');

        _agendaItemAjaxPanel.hidePanel();

        $('#reportEditor').trigger('report:referenceChange', agendaItemId);
        $('#reportEditor').trigger('report:actionChange', agendaItemId);
        $('#reportEditor').trigger('report:actionItemChange', agendaItemId);

        //window.location.hash = agendaItemScrollAnchor;
        //bringAnchorIntoView(agendaItemScrollAnchor);
        bringParentIntoView(_parentSection, _parentAgendaItem);
    }

    this.onReferenceChange = function(event, agendaItemId) {
        /// <summary>Populates the References partial panel.</summary>
        /// <param name="event">Details of the event being raised.</param>
        /// <param name="agendaItemId">ID of the agenda item currently being managed.</param>
        /// <remarks>Event must be fired using .trigger("report:referenceChange", [ agendaItemId ]).</remarks>

        // Ensure an agenda item ID was passed when the event was triggered.
        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var scrollAnchor = "preview-I-" + agendaItemId;

        var agendaItemRow = $(event.target).closest('li');
        var agendaItemRowId = agendaItemRow.data('id');

        // Load the panel from the server.
        var requestData = {
            agendaItemId: agendaItemId
        }
        _referenceAjaxPanel.loadPanel(requestData);
        //window.location.hash = scrollAnchor;
        //bringAnchorIntoView(scrollAnchor);
        bringParentIntoView(_parentSection, _parentAgendaItem);
    }

    this.onActionChange = function(event, agendaItemId) {
        /// <summary>Populates the Actions partial panel.</summary>
        /// <param name="event">Details of the event being raised.</param>
        /// <param name="agendaItemId">ID of the agenda item currently being managed.</param>
        /// <remarks>Event must be fired using .trigger("report:referenceChange", [ agendaItemId ]).</remarks>

        // Ensure an agenda item ID was passed when the event was triggered.
        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var scrollAnchor = "preview-I-" + agendaItemId;

        // Load the panel from the server.
        var requestData = {
            agendaItemId: agendaItemId
        }

        _actionAjaxPanel.loadPanel(requestData);
        //bringAnchorIntoView(scrollAnchor);
        bringParentIntoView(_parentSection, _parentAgendaItem);
    }

    this.onActionItemChange = function(event, agendaItemId) {
        /// <summary>Populates the Action Items partial panel.</summary>
        /// <param name="event">Details of the event being raised.</param>
        /// <param name="agendaItemId">ID of the agenda item currently being managed.</param>
        /// <remarks>Event must be fired using .trigger("report:referenceChange", [ agendaItemId ]).</remarks>

        // Ensure an agenda item ID was passed when the event was triggered.
        if (agendaItemId === undefined) {
            throw new Error('Undefined agendaItemId.');
        }

        var scrollAnchor = "preview-I-" + agendaItemId;

        // Load the panel from the server.
        var requestData = {
            agendaItemId: agendaItemId
        }

        _actionItemAjaxPanel.loadPanel(requestData);
        //bringAnchorIntoView(scrollAnchor);
        bringParentIntoView(_parentSection, _parentAgendaItem);
    }

    this.hideAgendaItemElementPanels = function() {
        /// <summary>Hides panels for agenda item elements (references, actions and action items).</summary>

        _referenceAjaxPanel.hidePanel();
        _actionAjaxPanel.hidePanel();
        _actionItemAjaxPanel.hidePanel();
        _parentAgendaItem = null;
    }

    function bringAnchorIntoView(anchor) {
        var element = document.getElementById(anchor);
        if (element) {
            element.scrollIntoView({
                block: 'start'
            });
        }
    }

    function bringParentIntoView(parentSection, parentAgendaItem) {
        if (parentAgendaItem) {
            bringAnchorIntoView(parentAgendaItem);
        } else if (parentSection) {
            bringAnchorIntoView(parentSection);
        }
    }
}