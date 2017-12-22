using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Configures the mapping between the <see cref="Document"/> domain object and the database.
    /// </summary>
    internal class DocumentMap : EntityTypeConfiguration<Document>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentMap"/> class.
        /// </summary>
        public DocumentMap()
        {
            ToTable(nameof(Document));

            HasKey(document => document.Id);

            Property(document => document.Title).IsRequired();

            Property(document => document.SequenceNumber).IsOptional();

            // Optional because documents with Document type don't have a number.
            Property(document => document.DocumentNumberBase).IsOptional();

            HasMany(document => document.Revisions).WithRequired(revision => revision.Document);
            HasRequired(document => document.Type);

            HasRequired(document => document.Group)
                .WithMany(group => group.Documents)
                .WillCascadeOnDelete(false);

            Ignore(document => document.DocumentNumber);
            Ignore(document => document.DocumentName);
            Ignore(document => document.Classification);
            Ignore(document => document.Releasability);
            Ignore(document => document.RevisionNumber);
        }
    }
}
