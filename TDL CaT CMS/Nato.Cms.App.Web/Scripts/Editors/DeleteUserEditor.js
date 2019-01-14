'use strict';
var AjaxPanel, ajaxHelpers;

/**
 * Initializes a new instance of the DeleteUserEditor.
 * @param {object} editor - The editor instance to work with.
 * @param {int} userId - The Id of the user being deleted.
 */
function DeleteUserEditor(editor, userId) {

    /**
     * @member _self - This instance.
     */
    var _self = this;

    /**
     * @member {object} _editor - jQuery object of the editor.
     */
    var _editor = editor;

    /**
     * @member {object} _globalRoleAjaxPanel - AjaxPanel for the global role check.
     */
    var _globalRoleAjaxPanel;

    /**
     * @member {bool} _globalRolePanelState - The state of the global role panel.
     */
    var _globalRolePanelState = false;

    /**
     * @member {object} _documentOriginatorAjaxPanel - AjaxPanel for the document originator check.
     */
    var _documentOriginatorAjaxPanel;

    /**
     * @member {bool} _documentOriginatorPanelState - The state of the document originator panel.
     */
    var _documentOriginatorPanelState = false;

    /**
     * @member {object} _documentCheckedOutAjaxPanel - AjaxPanel for the document checked out check.
     */
    var _documentCheckedOutAjaxPanel;

    /**
     * @member {bool} _documentCheckedOutPanelState - The state of the document checked out panel.
     */
    var _documentCheckedOutPanelState = false;

    /**
     * @member {object} _lastGroupManagerAjaxPanel - AjaxPanel for the last group manager check.
     */
    var _lastGroupManagerAjaxPanel;

    /**
     * @member {bool} _lastGroupManagerPanelState - The state of the last group manager panel.
     */
    var _lastGroupManagerPanelState = false;

    /**
     * @member {object} _lastHeadOfDelegationAjaxPanel - AjaxPanel for the last head of delegation check.
     */
    var _lastHeadOfDelegationAjaxPanel;

    /**
     * @member {bool} _lastHeadOfDelegationPanelState - The state of the last head of delegation panel.
     */
    var _lastHeadOfDelegationPanelState = false;

    /**
     * @member {object} _headOfBranchAjaxPanel - AjaxPanel for the head of branch check.
     */
    var _headOfBranchAjaxPanel;

    /**
     * @member {bool} _headOfBranchPanelState - The state of the head of branch panel.
     */
    var _headOfBranchPanelState = false;

    /**
     * @member {object} _currentReviewerAjaxPanel - AjaxPanel for the current reviewer check.
     */
    var _currentReviewerAjaxPanel;

    /**
     * @member {bool} _currentReviewerPanelState - The state of the current reviewer panel.
     */
    var _currentReviewerPanelState = false;

    /**
     * @member {object} _collaboratorOriginatorAjaxPanel - AjaxPanel for the collaborator originator check.
     */
    var _collaboratorOriginatorAjaxPanel;

    /**
     * @member {bool} _collaboratorOriginatorPanelState - The state of the collaboration originator panel.
     */
    var _collaboratorOriginatorPanelState = false;

    /**
     * @member {int} _userId - The Id of the user being deleted.
     */
    var _userId = userId;

    /**
     * @function initialiseEditor - Initialises the editor and adds event handlers.
     */
    this.initialiseEditor = function () {

        // Initialises variables and events.
        _self.initialiseAjaxPanels();
        _self.addEventHandlers();

        _editor.trigger('deleteUserShowPanels');
        _editor.trigger('deleteUserLoadPanels');
    }

    /**
     * @function initialiseAjaxPanels - Initialises the ajax panels.
     */
    this.initialiseAjaxPanels = function () {
        // Instantiates all the panels.
        _globalRoleAjaxPanel = new AjaxPanel($('#globalRolePanel'), '', _editor.data('globalRolePanelEndpoint'));
        _documentOriginatorAjaxPanel = new AjaxPanel($('#documentOriginatorPanel'), '', _editor.data('documentOriginatorPanelEndpoint'));
        _headOfBranchAjaxPanel = new AjaxPanel($('#headOfBranchPanel'), '', _editor.data('headOfBranchPanelEndpoint'));
        _lastGroupManagerAjaxPanel = new AjaxPanel($('#lastGroupManagerPanel'), '', _editor.data('lastGroupManagerPanelEndpoint'));
        _lastHeadOfDelegationAjaxPanel = new AjaxPanel($('#lastHeadOfDelegationPanel'), '', _editor.data('lastHeadOfDelegationPanelEndpoint'));
        _documentCheckedOutAjaxPanel = new AjaxPanel($('#documentCheckedOutPanel'), '', _editor.data('documentCheckedOutPanelEndpoint'));
        _collaboratorOriginatorAjaxPanel = new AjaxPanel($('#originatorOfCollaborationPanel'), 'Collaborator originator check', _editor.data('originatorOfCollaborationPanelEndpoint'));

        // TODO: Uncomment when implemented.
        /*
        _currentReviewerAjaxPanel = new AjaxPanel($('#currentReviewerPanel'), 'Current reviewer check', _editor.data('currentReviewerPanelEndpoint'));
        */
    }

    /**
     * @function onPanelLoad - Method for checking to see if all panels have loaded with the correct state.
     * @param {string} panelName - The name of the panel that has loaded.
     * @param {string} panelState - The state of the panel that has loaded.
     */
    this.onPanelLoad = function (panelName, panelState) {
        switch (panelName) {
            case 'globalRolePanel':
                if (panelState === 'True') {
                    _globalRolePanelState = true;
                }
                break;
            case 'documentOriginatorPanel':
                if (panelState === 'True') {
                    _documentOriginatorPanelState = true;
                }
                break;
            case 'headOfBranchPanel':
                if (panelState === 'True') {
                    _headOfBranchPanelState = true;
                }
                break;
            case 'lastGroupManagerPanel':
                if (panelState === 'True') {
                    _lastGroupManagerPanelState = true;
                }
                break;
            case 'lastHeadOfDelegationPanel':
                if (panelState === 'True') {
                    _lastHeadOfDelegationPanelState = true;
                }
                break;
            case 'documentCheckedOutPanel':
                if (panelState === 'True') {
                    _documentCheckedOutPanelState = true;
                }
                break;
            case 'collaboratorOriginatorPanel':
                if (panelState === 'True') {
                    _collaboratorOriginatorPanelState = true;
                }
                break;
            // TODO: Uncomment when implemented.
            /*
            case 'currentReviewerPanel':
                if (panelState === 'False') {
                    _currentReviewerPanelState = true;
                }
                break;
            */
        }

        _self.checkPanelStates();
    }

    /**
     * @function addEventHandlers - Adds the event handlers.
     */
    this.addEventHandlers = function () {
        _editor.on('deleteUserShowPanels', _self.showPanels);
        _editor.on('deleteUserLoadPanels', _self.loadPanels);
        _editor.on('deleteUserSetToProcessing', _self.setToProcessing);
        $(document).on('deleteUserPanelLoaded', function (event, panelName, panelState) {
            event.preventDefault();
            _self.onPanelLoad(panelName, panelState);
        });
    }

    /**
     * @function checkPanelStates - Checks all the panel states to ensure that they are all true.
     */
    this.checkPanelStates = function () {
        // TODO: implement the other panel state checks when implemented.
        if (_globalRolePanelState === true &&
            _documentOriginatorPanelState === true &&
            _headOfBranchPanelState === true &&
            _lastGroupManagerPanelState === true &&
            _lastHeadOfDelegationPanelState === true &&
            _documentCheckedOutPanelState === true &&
            _collaboratorOriginatorPanelState === true) {
            $(document).trigger('deleteUserEnableDeleteUserButton');
        }
    }

    /**
     * @function showPanels - shows the panels.
     */
    this.showPanels = function () {
        _globalRoleAjaxPanel.showPanel();
        _documentOriginatorAjaxPanel.showPanel();
        _headOfBranchAjaxPanel.showPanel();
        _lastGroupManagerAjaxPanel.showPanel();
        _lastHeadOfDelegationAjaxPanel.showPanel();
        _documentCheckedOutAjaxPanel.showPanel();
        _collaboratorOriginatorAjaxPanel.showPanel()
        // TODO: Uncomment when implemented.
        /*
        _currentReviewerAjaxPanel.showPanel();
        */
    }

    /**
     * @function loadPanels - loads the panels.
     */
    this.loadPanels = function () {
        _globalRoleAjaxPanel.loadPanel(_userId, false);
        _documentOriginatorAjaxPanel.loadPanel(_userId, false);
        _headOfBranchAjaxPanel.loadPanel(_userId, false);
        _lastGroupManagerAjaxPanel.loadPanel(_userId, false);
        _lastHeadOfDelegationAjaxPanel.loadPanel(_userId, false);
        _documentCheckedOutAjaxPanel.loadPanel(_userId, false);
        _collaboratorOriginatorAjaxPanel.loadPanel(_userId, false);
        // TODO: Uncomment when implemented.
        /*
        _currentReviewerAjaxPanel.loadPanel(_userId, false);
        */
    }
}