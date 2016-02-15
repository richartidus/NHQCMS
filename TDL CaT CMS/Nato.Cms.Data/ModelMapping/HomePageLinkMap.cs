using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    public class HomePageLinklMap : EntityTypeConfiguration<HomeGroupLinkModel>
    {
        public HomePageLinklMap()
        {
            Property(m => m.DisplayText).IsRequired();
            Property(m => m.RedirectLink).IsRequired();
        }
    }
}
