using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class HomePageLinklMap : EntityTypeConfiguration<HomeGroupLinkModel>
    {
        public HomePageLinklMap()
        {
            ToTable(nameof(HomeGroupLinkModel));

            Property(m => m.DisplayText).IsRequired();
            Property(m => m.RedirectLink).IsRequired();
        }
    }
}
