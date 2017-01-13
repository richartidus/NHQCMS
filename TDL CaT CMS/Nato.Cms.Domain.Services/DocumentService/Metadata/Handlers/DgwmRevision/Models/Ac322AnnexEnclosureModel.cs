using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision.Models
{
    /// <summary>
    /// Model containing information about an <see cref="Ac322Document"/>s annexes and enclosures.
    /// </summary>
    internal class Ac322AnnexEnclosureModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322AnnexEnclosureModel"/> class.
        /// </summary>
        /// <param name="ac322Document">Document containing annexes / enclosures.</param>
        public Ac322AnnexEnclosureModel(Ac322Document ac322Document)
        {
            Annexes = ac322Document.Annexes;
            Enclosures = ac322Document.Enclosures;
        }

        /// <summary>
        /// Gets the annexes for the document.
        /// </summary>
        public IEnumerable<Ac322DocumentAnnex> Annexes { get; }

        /// <summary>
        /// Gets the enclosures for the document.
        /// </summary>
        public IEnumerable<Ac322DocumentEnclosure> Enclosures { get; }
    }
}
