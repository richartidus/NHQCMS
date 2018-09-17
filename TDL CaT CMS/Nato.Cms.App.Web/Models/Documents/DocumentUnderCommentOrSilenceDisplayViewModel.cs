using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Represents a single document under a comment period or silence procedure.
    /// </summary>
    public class DocumentUnderCommentOrSilenceDisplayViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUnderCommentOrSilenceDisplayViewModel"/> class.
        /// </summary>
        /// <param name="imsDocument">The document to build the view model with.</param>
        public DocumentUnderCommentOrSilenceDisplayViewModel(ImsDocument imsDocument)
        {
            if (imsDocument == null)
            {
                throw new ArgumentNullException(nameof(imsDocument), "Cannot be null");
            }

            DocumentId = imsDocument.Id;
            DocumentNumber = imsDocument.DocumentNumber;
            Title = imsDocument.Title;
            if (imsDocument.EndOfCommentOrSilence.HasValue)
            {
                EndOfCommentPeriodOrSilenceProcedure = imsDocument.EndOfCommentOrSilence.Value;
            }

            ActionType = imsDocument.ActionType;
            ActionOfficers = imsDocument
                .ActionOfficers
                .Select(officer => officer.DisplayName);
            PublishStatus = imsDocument.Revisions.First().Status;
        }

        /// <summary>
        /// Gets or sets the Id of the document.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the document number.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the end date of the comment period or silence procedure.
        /// </summary>
        [DisplayName("End of Comment Period / Silence Procedure")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm:ss}Z")]
        public DateTime EndOfCommentPeriodOrSilenceProcedure { get; set; }

        /// <summary>
        /// Gets or sets action type of the document.
        /// </summary>
        [DisplayName("Action Type")]
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// Gets or sets the action officers of the document.
        /// </summary>
        [DisplayName("Action Officers")]
        public IEnumerable<string> ActionOfficers { get; set; }

        /// <summary>
        /// Gets or sets the status of the document.
        /// </summary>
        public RevisionStatus PublishStatus { get; set; }

        /// <summary>
        /// Gets the status of the document.
        /// </summary>
        public string Status
        {
            get
            {
                var returnString = string.Empty;
                if (PublishStatus == RevisionStatus.ApprovedForComments ||
                    PublishStatus == RevisionStatus.Approved)
                {
                    returnString = "Published";
                }
                else
                {
                    returnString = "Draft";
                }
                return returnString;
            }
        }
    }
}
