using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocument
{
    /// <summary>
    /// View-model for Movement Record Document views.
    /// </summary>
    public class MovementRecordViewModel : MeetingDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MovementRecordViewModel"/> class.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> to construct the view model from.</param>
        /// <param name="movementRecordModel"><see cref="MovementRecordModel"/> to construct the view model from.</param>
        public MovementRecordViewModel(Meeting meeting, MovementRecordModel movementRecordModel)
            : base(meeting)
        {
            MovementRecord = movementRecordModel;
        }

        /// <summary>
        /// Gets the <see cref="MovementRecordModel"/>.
        /// </summary>
        public MovementRecordModel MovementRecord { get; }
    }
}
