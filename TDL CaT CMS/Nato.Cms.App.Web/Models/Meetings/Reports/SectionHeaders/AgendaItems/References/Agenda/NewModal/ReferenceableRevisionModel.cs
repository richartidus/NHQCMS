using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal
{
    /// <summary>
    /// View model for an individual <see cref="Revision"/> that can be referenced in an <see cref="AgendaReference"/>.
    /// </summary>
    public class ReferenceableRevisionModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceableRevisionModel"/> class.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> that can be referenced.</param>
        public ReferenceableRevisionModel(Revision revision)
        {
            if (revision == null)
            {
                throw new ArgumentNullException(nameof(revision));
            }

            Id = revision.Id;
            DocumentNumberForRevision = revision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Gets the ID for the <see cref="Revision"/> that can be referenced.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the document number / title for the <see cref="Revision"/> that can be referenced.
        /// </summary>
        public string DocumentNumberForRevision { get; private set; }
    }
}