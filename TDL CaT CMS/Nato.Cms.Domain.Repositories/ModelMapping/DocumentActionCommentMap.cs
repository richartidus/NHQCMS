using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Database mapping information for <see cref="DocumentActionComment"/>.
    /// </summary>
    public class DocumentActionCommentMap : EntityTypeConfiguration<DocumentActionComment>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentMap"/> class.
        /// </summary>
        public DocumentActionCommentMap()
        {
            ToTable(nameof(DocumentActionComment));

            Property(x => x.Comment)
                .IsRequired()
                .HasMaxLength(DocumentActionComment.MaximumCommentLength);
            Property(x => x.TimeSubmitted).IsRequired();

            HasRequired(x => x.Document);
            HasRequired(x => x.Author);
        }
    }
}
