using System.Collections.Generic;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Base view model for <see cref="BaseAction"/>s shown in a meeting report previews.
    /// </summary>
    /// <typeparam name="TAction">Type of action the view model represents.</typeparam>
    public abstract class BaseActionPreviewViewModel<TAction> : IActionPreviewModel
        where TAction : BaseAction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionPreviewViewModel{T}"/> class.
        /// </summary>
        /// <param name="action"><see cref="BaseAction"/> to represent.</param>
        protected BaseActionPreviewViewModel(TAction action)
        {
            Id = action.Id;
            Position = action.Position;
            Description = action.Description;
        }

        public int Id { get; }

        /// <summary>
        /// Gets the position of the action.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the description of the action.
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Gets or sets the <see cref="BaseActionItem"/> details associated with the action.
        /// </summary>
        public IActionItemPreviewModel ActionItem { get; protected set; }

        /// <summary>
        /// Gets a value indicating whether the action is retained.
        /// </summary>
        public abstract bool Retained { get; }

        /// <summary>
        /// Gets the details of comments associated with the action.
        /// </summary>
        public abstract IEnumerable<RecordActionCommentPreviewViewModel> Comments { get; }

        /// <summary>
        /// Gets or sets the styles to apply to the element.
        /// </summary>
        public ReportStyle Styles { get; protected set; }
    }
}