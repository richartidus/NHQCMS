using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    /// <summary>
    /// Configures the mapping between the <see cref="Ac322DocumentAnnex"/> domain object and the database.
    /// </summary>
    internal class Ac322DocumentReferenceMap : Ac322DocumentAttachmentMap<Ac322DocumentReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReferenceMap"/> class.
        /// </summary>
        public Ac322DocumentReferenceMap()
        {
            ToTable(nameof(Ac322DocumentReference));
        }
    }
}
