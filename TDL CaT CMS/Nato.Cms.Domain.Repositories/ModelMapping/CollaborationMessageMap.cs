using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Mapping process for the <see cref="CollaborationMessage"/> entity.
    /// </summary>
    public class CollaborationMessageMap : EntityTypeConfiguration<CollaborationMessage>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationMessageMap"/> class.
        /// </summary>
        public CollaborationMessageMap()
        {
            ToTable(nameof(CollaborationMessage));

            HasKey(message => message.Id);

            Property(message => message.Message)
                .IsRequired()
                .HasMaxLength(CollaborationMessage.MaximumMessageLength);

            Property(message => message.TimeSubmitted)
                .IsRequired();

            HasRequired(message => message.Author);

            HasRequired(message => message.Collaboration);
        }
    }
}
