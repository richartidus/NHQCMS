using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
