using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.ModelMapping
{
    public class HomeGroupModelMap : EntityTypeConfiguration<HomeGroupModel>
    {
        public HomeGroupModelMap()
        {
            ToTable("HomePage");
           
       
            Property(m=>m.GroupId)
                .IsOptional()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_group") { IsUnique = true }));

            HasMany(m => m.QuickLinks)
                .WithRequired()
                .HasForeignKey(x => x.HomeGroupModelID);

            

        }
    }
}
