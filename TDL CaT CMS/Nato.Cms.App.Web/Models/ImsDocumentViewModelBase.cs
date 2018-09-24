using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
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
        /// Gets or sets the workflow currently open for the document
        /// </summary>
        public DgwmWorkflow Workflow { get; set; }

        /// <summary>
        /// Gets or sets the user currently reviewing the workflow
        /// </summary>
        public string UserReviewing { get; set; }

        /// <summary>
        /// Gets or sets the type of action to be taken with the document
        /// </summary>
        [DisplayName("Action")]
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// Gets or sets the end date of the comment period / silence procedure.
        /// </summary>
        [DisplayName("End of Comment/Silence")]
        [DisplayFormat(DataFormatString = "{0:dd MMM yyyy hh:mm}")]
        public DateTime EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether an action sheet is required.
        /// </summary>
        [DisplayName("Action Sheet")]
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether french translation is required.
        /// </summary>
        [DisplayName("French")]
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets or sets the remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the addressee of the document
        /// </summary>
        [DisplayName("SSDL or Addressee")]
        public string Addressee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document is currently checked out to the current user
        /// The extension documents of the current Ac322 Document
        /// </summary>
        public bool IsCheckedOutToUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a user can start a review workflow.
        /// </summary>
        public bool CanStartReview { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a user can manage a review workflow.
        /// </summary>
        public bool CanManageReview { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is the current reviewer of the workflow (If there is one).
        /// </summary>
        public bool IsCurrentReviewer { get; set; }

        /// <summary>
        /// Gets a value indicating whether the current <see cref="User"/> can end the Comment Period / Silence Procedure.
        /// </summary>
        /// <remarks>Silence / comment period cannot be closed if the document has been ApprovedForComments, as the publish button does the same.</remarks>
        public bool CanCloseCommentPeriodOrSilenceProcedure
        {
            get
            {
                return CanEditMetaData
                    && Draft?.RevisionStatus != RevisionStatus.ApprovedForComments
                    && EndOfCommentOrSilence > DateTime.UtcNow;
            }
        }
    }
}
