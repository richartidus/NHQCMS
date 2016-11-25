using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Contains
    /// </summary>
    public class DocumentCollaborationMap : EntityTypeConfiguration<DocumentCollaboration>
    {
        /// <summary>
        /// Constructor for map
        /// </summary>
        public DocumentCollaborationMap()
        {
            ToTable(nameof(DocumentCollaboration));

            HasRequired(collaboration => collaboration.Revision);
            HasMany(collaboration => collaboration.Collaborators);
        }
    }
}
