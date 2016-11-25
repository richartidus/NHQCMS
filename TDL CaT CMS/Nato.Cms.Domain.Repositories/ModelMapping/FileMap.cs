using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Configures the mapping between the <see cref="File"/> domain object and the database.
    /// </summary>
    internal class FileMap : EntityTypeConfiguration<File>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FileMap"/> class.
        /// </summary>
        public FileMap()
        {
            ToTable(nameof(File));

            HasKey(file => file.Id);
            Property(file => file.Name).IsRequired();
            Property(file => file.UploadedDate).IsRequired();
            HasRequired(file => file.Type);
            Ignore(file => file.FullFileName);

            HasOptional(file => file.DmtOnlyRevisionDraftFile).WithOptionalPrincipal(revision => revision.DraftFile);
            HasOptional(file => file.DmtOnlyRevisionPublishFile).WithOptionalPrincipal(revision => revision.PublishedFile);
            HasOptional(file => file.DmtOnlyRevisionPublishOriginalFile).WithOptionalPrincipal(revision => revision.PublishedOriginalFile);
        }
    }
}
