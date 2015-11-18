using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    class ImsHeaderLogoMap : EntityTypeConfiguration<ImsHeaderLogo>
    {
        /// <summary>
        /// The maximum length allowed for a filename on Windows and NTFS.
        /// </summary>
        private const int MAX_FILENAME_LENGTH = 260;

        /// <summary>
        /// Creates a map for EF between the SQL database and the ImsHeaderLogo domain model.
        /// </summary>
        public ImsHeaderLogoMap()
        {
            ToTable("ImsHeaderLogo");

            HasKey(imsHeaderLogo => imsHeaderLogo.Id);

            Property(imsHeaderLogo => imsHeaderLogo.ImsDocumentTypeId)
                .IsRequired()
                //Creates a unique index across ImsDocumentType and DisplayName.
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("ix_displayname_imsdocumenttype_unique", 1) { IsUnique = true }));

            Property(imsHeaderLogo => imsHeaderLogo.DisplayName)
                .IsRequired()
                .HasMaxLength(50)
                //Creates a unique index across ImsDocumentType and DisplayName.
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("ix_displayname_imsdocumenttype_unique", 2) { IsUnique = true }));

            Property(imsHeaderLogo => imsHeaderLogo.ImageFileName)
                .IsRequired()
                .HasMaxLength(MAX_FILENAME_LENGTH)
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("ix_imagefilename_unique", 1) { IsUnique = true }));
        }
    }
}
