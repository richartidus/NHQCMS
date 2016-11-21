using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    class Ac322DocumentAnnexMap : Ac322DocumentAttachmentMap<Ac322DocumentAnnex>
    {
        public Ac322DocumentAnnexMap()
        {
            ToTable(nameof(Ac322DocumentAnnex));
        }
    }
}
