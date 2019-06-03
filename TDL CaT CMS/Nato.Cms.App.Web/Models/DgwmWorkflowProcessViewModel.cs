using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.DocumentReview;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Type of message being displayed
    /// </summary>
    public enum MessageType
    {
        Error = 1,

        Success = 2,

        Info = 3
    }

    /// <summary>
    /// Class for storing a message meant for the view
    /// </summary>
    public class ProcessViewModelMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessViewModelMessage"/> class.
        /// </summary>
        /// <param name="type">Type of message, Error or Success</param>
        /// <param name="message">Message content</param>
        public ProcessViewModelMessage(MessageType type, string message)
        {
            Content = message;
            MessageType = type;
        }

        /// <summary>
        /// Gets or sets the type of message
        /// </summary>
        public MessageType MessageType { get; set; }

        /// <summary>
        /// Gets or sets the content of the message
        /// </summary>
        public string Content { get; set; }
    }

    /// <summary>
    /// View model representing a DgwmWorkflow process
    /// </summary>
    public class DgwmWorkflowProcessViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the document being reviewed.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the workflow that the view model represents
        /// </summary>
        public int WorkFlowId { get; set; }

        /// <summary>
        /// Gets or sets the view model message depicting the success or failure of operations
        /// </summary>
        public ProcessViewModelMessage Message { get; set; }

        /// <summary>
        /// Gets or sets a list of review lines that are attached to the workflow
        /// </summary>
        public List<DgwmWorkflowReviewLineViewModel> ReviewLines { get; set; }

        /// <summary>
        /// Gets or sets the current state of the workflow
        /// </summary>
        public DgwmWorkflowState State { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the line is the active line
        /// </summary>
        public bool IsActiveReviewer { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> was the previous reviewer.
        /// </summary>
        public bool IsPreviousReviewer { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DgwmWorkflowReviewLine"/> that is currently reviewing.
        /// </summary>
        public int? ReviewingLineId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the process is to be shown as an editing view
        /// </summary>
        public bool IsEditing { get; set; }

        /// <summary>
        /// Gets or sets a list of Ids of editable review lines by the current logged in user
        /// </summary>
        public List<int> EditableReviewLines { get; set; }

        /// <summary>
        /// Gets or sets a select list of the reviewers that a rejected document can be sent to
        /// </summary>
        public SelectList ReturnReviewers { get; set; }

        /// <summary>
        /// Gets or sets the containing the comment for any review that takes place
        /// </summary>
        [DataType(DataType.MultilineText)]
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the SelectReviewId.
        /// </summary>
        public int? SelectReviewerId { get; set; }

        /// <summary>
        /// Gets or sets the selected review line to start the review process from.
        /// </summary>
        public int? SelectedReviewLineId { get; set; }

        /// <summary>
        /// Gets or sets the decision made.
        /// </summary>
        public DgwmWorkflowReviewLineState Decision { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that is currently logged into the system
        /// </summary>
        public User CurrentUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document is an <see cref="Ac322Document"/> with a draft
        /// <see cref="ImsHeaderLogo"/>.
        /// </summary>
        public bool Ac322HeaderLogoDraft { get; set; }

        /// <summary>
        /// Gets or sets the sequence context.
        /// </summary>
        public SequenceContextModel SequenceContext { get; set; }

        /// <summary>
        /// Gets or sets the state of the sequence.
        /// </summary>
        public ReviewSequenceState SequenceState { get; set; }

        /// <summary>
        /// Gets or sets the action type of the review.
        /// </summary>
        /// <remarks>
        /// Used as a reply action for a rejectee.
        /// </remarks>
        public ReviewActionType ActionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user can manage the review workflow.
        /// </summary>
        public bool CanManage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is in the review sequence.
        /// </summary>
        public bool IsInReviewSequence { get; set; }
    }
}
