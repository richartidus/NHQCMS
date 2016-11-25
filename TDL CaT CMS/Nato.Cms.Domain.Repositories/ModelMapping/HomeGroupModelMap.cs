using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class HomeGroupModelMap : EntityTypeConfiguration<HomeGroupModel>
    {
        public HomeGroupModelMap()
        {
            ToTable(nameof(HomeGroupModel));

            Property(m => m.GroupId)
                .IsOptional()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_group") { IsUnique = true }));

            HasMany(m => m.QuickLinks)
                .WithRequired()
                .HasForeignKey(x => x.HomeGroupModelID);
        }
    }
}
