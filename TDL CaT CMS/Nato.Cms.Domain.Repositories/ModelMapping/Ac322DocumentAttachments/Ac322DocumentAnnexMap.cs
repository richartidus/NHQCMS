using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Ac322DocumentAnnex"/> domain object and the database.
    /// </summary>
    internal class Ac322DocumentAnnexMap : Ac322DocumentAttachmentMap<Ac322DocumentAnnex>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAnnexMap"/> class.
        /// </summary>
        public Ac322DocumentAnnexMap()
        {
            ToTable(nameof(Ac322DocumentAnnex));
        }
    }
}
