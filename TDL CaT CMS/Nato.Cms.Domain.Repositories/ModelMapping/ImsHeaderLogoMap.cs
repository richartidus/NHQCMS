using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ImsHeaderLogoMap : EntityTypeConfiguration<ImsHeaderLogo>
    {
        /// <summary>
        /// Creates a map for EF between the SQL database and the ImsHeaderLogo domain model.
        /// </summary>
        public ImsHeaderLogoMap()
        {
            ToTable(nameof(ImsHeaderLogo));

            HasKey(imsHeaderLogo => imsHeaderLogo.Id);

            Property(imsHeaderLogo => imsHeaderLogo.ImsDocumentTypeId)
                .IsRequired()

                // Creates a unique index across ImsDocumentType and DisplayName.
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(
                        new IndexAttribute("ix_displayname_imsdocumenttype_unique", 1) { IsUnique = true }));

            Property(imsHeaderLogo => imsHeaderLogo.DisplayName)
                .IsRequired()
                .HasMaxLength(ImsHeaderLogo.MAX_DISPLAY_NAME_LENGTH)

                // Creates a unique index across ImsDocumentType and DisplayName.
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(
                        new IndexAttribute("ix_displayname_imsdocumenttype_unique", 2) { IsUnique = true }));

            Property(imsHeaderLogo => imsHeaderLogo.ImageFileName)
                .IsRequired()
                .HasMaxLength(ImsHeaderLogo.MAX_FILENAME_LENGTH)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_imagefilename_unique", 1) { IsUnique = true }));
        }
    }
}
