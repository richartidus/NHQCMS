using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Base view model for <see cref="BaseReference"/>s shown in a meeting report previews.
    /// </summary>
    /// <typeparam name="TReference">Type of reference the view model represents.</typeparam>
    public abstract class BaseReferencePreviewViewModel<TReference>
        : IStyleableReportElement
        where TReference : BaseReference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseReferencePreviewViewModel{T}"/> class.
        /// </summary>
        /// <param name="reference"><see cref="BaseReference"/> to represent.</param>
        protected BaseReferencePreviewViewModel(TReference reference)
        {
            Position = reference.Position;
            RevisionDocumentNumber = reference.Revision.DocumentNumberForRevision;
            RevisionId = reference.Revision.Id;

            if (reference.IsInitialRaising)
            {
                Styles |= ReportStyle.Bold;
            }
        }

        /// <summary>
        /// Gets the position of the item.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the document number of the revision being referenced.
        /// </summary>
        public string RevisionDocumentNumber { get; }

        /// <summary>
        /// Gets the ID of the revision being referenced.
        /// </summary>
        public int RevisionId { get; }

        /// <summary>
        /// Gets or sets the styles to apply to the element.
        /// </summary>
        public ReportStyle Styles { get; protected set; }
    }
}