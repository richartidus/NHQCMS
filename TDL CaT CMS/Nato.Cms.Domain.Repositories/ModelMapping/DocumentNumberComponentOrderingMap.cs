using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Contains mapping information between the database and the DocumentNumberComponentOrdering model
    /// </summary>
    internal class DocumentNumberComponentOrderingMap : EntityTypeConfiguration<DocumentNumberComponentOrdering>
    {
        public DocumentNumberComponentOrderingMap()
        {
            ToTable(nameof(DocumentNumberComponentOrdering));

            HasKey(dnco => dnco.Id);
            Property(dnco => dnco.Order)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Order") { IsUnique = true })).HasMaxLength(250);
        }
    }
}
