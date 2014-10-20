using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Contains mapping information between the database and the Service model
    /// </summary>
    class ServiceMap : EntityTypeConfiguration<Service>
    {
        public ServiceMap()
        {
            this.ToTable("Service");
            this.HasKey(service => service.Id);

            this.Property(service => service.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(25);
        }
    }
}
