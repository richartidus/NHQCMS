using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class FileMap : EntityTypeConfiguration<File>
    {
        public FileMap()
        {
            ToTable("File");
            HasKey(f => f.Id);
            Property(f => f.Name).IsRequired();
            Property(f => f.UploadedDate).IsRequired();
            HasRequired(f => f.Type);
            Ignore(f => f.FullFileName);

            //Maps the Revision navigation property to the revision the file belongs to.
            HasOptional(file => file.Revision).WithOptionalPrincipal(revision => revision.File);
        }
    }
}
