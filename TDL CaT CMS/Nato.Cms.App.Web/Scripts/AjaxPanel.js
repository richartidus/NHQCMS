'use strict';
function AjaxPanel(panelElement, title) {
    /// <summary>Object that represents a bootstrap panel that is loaded via AJAX.</summary>
    /// <param name="panelElement" type="Object">jQuery object of the panel in the DOM.</param>
    /// <param name="title" type="String">Title to show in the panel's heading.</param>

    /// <field name="_panelElement" type="Object">jQuery object of the panel in the DOM.</field>
    var _panelElement = panelElement;

    /// <field name="_title" type="String">Title to show in the panel's heading.</field>
    var _title = title;

    this.showPanel = function () {
        /// <summary>Shows the panel.</summary>

        _panelElement.removeClass('hide');
    }

    this.hidePanel = function () {
        /// <summary>Hides the panel.</summary>

        _panelElement.addClass('hide');
    }

    this.setProcessingState = function () {
        /// <summary>Replaces the panels content to show a processing message.</summary>

        this.clearPanel();
        this.setPanelBodyHtml('<i class="fa fa-spinner fa-spin"></i> Processing...');
    }

    this.setPanelBodyHtml = function (html) {
        /// <summary>Replaces the contents of panel-body elements with HTML.</summary>
        /// <param name="html" type="String">HTML to replace the panel-body content with.</param>

        this.ensureBodyExists();
        this.getPanelBody().html(html);
    }

    this.setPanelHtml = function (html) {
        /// <summary>Replaces the contents of the whole panel with HTML.</summary>
        /// <param name="html" type="String">HTML to replace the panel with.</param>

        _panelElement.html(html);
    }

    this.ensureBodyExists = function () {
        /// <summary>Ensures that there is a panel-body element within the panel. Creates if not.</summary>

        if (this.getPanelBody().length === 0) {
            // Body does not exist; create one and add it after the heading.
            var panelBody = $('<div/>')
                .addClass('panel-body');

            panelBody.insertAfter(this.getPanelHeading());
        }
    }

    this.clearPanel = function () {
        /// <summary>Removes all panel content with just the panel's heading.</summary>

        _panelElement.empty();
        _panelElement.append(this.createHeadingObject());
    }

    this.getPanelHeading = function () {
        /// <summary>Gets the jQuery object of the panel's heading.</summary>
        /// <returns type="Object">jQuery object of the panel's heading.</returns>

        return _panelElement.children('.panel-heading');
    }

    this.getPanelBody = function () {
        /// <summary>Gets the jQuery object of the panel's body.</summary>
        /// <returns type="Object">jQuery object of the panel's body.</returns>

        return _panelElement.children('.panel-body');
    }

    this.createHeadingObject = function () {
        /// <summary>Creates a jQuery object containing a panel heading.</summary>
        /// <returns type="Object">jQuery object of the created panel heading.</returns>

        var panelTitle = $('<h3/>')
            .addClass('panel-title')
            .text(_title);

        var panelHeading = $('<div/>')
            .addClass('panel-heading')
            .append(panelTitle);

        return panelHeading;
    }
}