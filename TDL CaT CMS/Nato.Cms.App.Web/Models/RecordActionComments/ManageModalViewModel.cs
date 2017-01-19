using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.RecordActionComments.ManageModal
{
    /// <summary>
    /// View model for managing <see cref="RecordActionComment"/>s assigned to a <see cref="RecordAction"/>.
    /// </summary>
    public class ManageModalViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ManageModalViewModel"/> class.
        /// </summary>
        /// <param name="recordAction">Action that comments are being edited on.</param>
        public ManageModalViewModel(RecordAction recordAction)
        {
            if (recordAction == null)
            {
                throw new ArgumentNullException(nameof(recordAction));
            }

            ActionId = recordAction.Id;
            ActionDescription = recordAction.Description;

            Comments = recordAction
                .Comments
                .Select(comment => new CommentViewModel(comment))
                .OrderBy(viewModel => viewModel.Position);
        }

        /// <summary>
        /// Gets the ID of the action having it's comments managed.
        /// </summary>
        public int ActionId { get; }

        /// <summary>
        /// Gets the description of the action that is having it's comments managed.
        /// </summary>
        public string ActionDescription { get; }

        /// <summary>
        /// Gets the comments that exist for the action.
        /// </summary>
        public IEnumerable<CommentViewModel> Comments { get; }
    }
}