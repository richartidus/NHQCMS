using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers.DgwmRevision.thing
{
    internal class Ac322AnnexEnclosureHolder
    {
        public Ac322AnnexEnclosureHolder(Ac322Document ac322Document)
        {
            Annexes = ac322Document.Annexes;
            Enclosures = ac322Document.Enclosures;
        }

        public IEnumerable<Ac322DocumentAnnex> Annexes { get; }

        public IEnumerable<Ac322DocumentEnclosure> Enclosures { get; }
    }
}
