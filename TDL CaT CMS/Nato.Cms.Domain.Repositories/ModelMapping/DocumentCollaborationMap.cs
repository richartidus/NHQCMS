using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Database mapping information for <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class DocumentCollaborationMap : EntityTypeConfiguration<DocumentCollaboration>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCollaborationMap"/> class.
        /// </summary>
        public DocumentCollaborationMap()
        {
            ToTable(nameof(DocumentCollaboration));

            HasRequired(collaboration => collaboration.Revision);
            HasMany(collaboration => collaboration.Collaborators);
        }
    }
}
