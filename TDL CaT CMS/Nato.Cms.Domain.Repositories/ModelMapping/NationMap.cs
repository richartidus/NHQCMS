using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping infomration between Nation entity type and database
    /// </summary>
    internal class NationMap : EntityTypeConfiguration<Nation>
    {
        public NationMap()
        {
            ToTable("Nation");

            Property(nation => nation.ShortAbbreviation)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_ShortAbbreviation") { IsUnique = true }))
                .HasMaxLength(Nation.ShortAbbreviationLength);
        }
    }
}
