using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Base view model from which IMS view models can be based on
    /// </summary>
    public class ImsDocumentViewModelBase : DocumentViewModel
    {
        /// <summary>
        /// Gets or sets the action officers.
        /// </summary>
        [DisplayName("Action Officers")]
        public IEnumerable<string> ActionOfficers { get; set; }

        /// <summary>
        /// The workflow currently open for the document
        /// </summary>
        public DgwmWorkflow Workflow { get; set; }

        /// <summary>
        /// Indicates who is currently reviewing the workflow
        /// </summary>
        public string UserReviewing { get; set; }

        /// <summary>
        /// The type of action to be taken with the document
        /// </summary>
        [DisplayName("Action")]
        public ImsDocumentActionType ActionType { get; set; }

        [DisplayName("End of Comment/Silence")]
        public string EndOfCommentOrSilence { get; set; }

        [DisplayName("Action Sheet")]
        public bool ActionSheetRequired { get; set; }

        [DisplayName("French")]
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Addressee of the document
        /// </summary>
        [DisplayName("SSDL or Addressee")]
        public string Addressee { get; set; }

        /// <summary>
        /// Returns a boolean value as to whether the document is currently checked out to the current user
        /// The extension documents of the current Ac322 Document
        /// </summary>
        public bool IsCheckedOutToUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> can end the Comment Period / Silence Procedure.
        /// </summary>
        public bool CanCloseCommentPeriodOrSilenceProcedure { get; set; }
    }
}
