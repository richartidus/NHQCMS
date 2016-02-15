using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Contains 
    /// </summary>
    public class DocumentCollaborationMap:EntityTypeConfiguration<DocumentCollaboration>
    {
        /// <summary>
        /// Constructor for map
        /// </summary>
        public DocumentCollaborationMap()
        {
            HasRequired(collaboration => collaboration.Revision);
            HasMany(collaboration => collaboration.Collaborators);

        }

    }
}
