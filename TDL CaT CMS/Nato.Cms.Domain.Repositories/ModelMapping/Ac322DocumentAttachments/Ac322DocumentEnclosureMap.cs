using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Ac322DocumentEnclosure"/> domain object and the database.
    /// </summary>
    internal class Ac322DocumentEnclosureMap : Ac322DocumentAttachmentMap<Ac322DocumentEnclosure>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentEnclosureMap"/> class.
        /// </summary>
        public Ac322DocumentEnclosureMap()
        {
            ToTable(nameof(Ac322DocumentEnclosure));
        }
    }
}
