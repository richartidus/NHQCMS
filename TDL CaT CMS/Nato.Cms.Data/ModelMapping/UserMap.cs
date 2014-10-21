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
    /// <summary>
    /// Responsible for containing mapping information between User entity type and database
    /// </summary>
    class UserMap : EntityTypeConfiguration<User>
    {
        public UserMap()
        {
            this.ToTable("User");           
            this.HasKey(user => user.Id);

            this.Property(user => user.LastName)
                .IsRequired()
                .HasMaxLength(30);

            this.Property(user => user.FirstName)
                .IsRequired()
                .HasMaxLength(30);

            this.Property(user => user.Organisation)
                .IsRequired()
                .HasMaxLength(30);

            this.Property(user => user.Position)
                .IsRequired()
                .HasMaxLength(50);

            this.Property(user => user.Email)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Email") { IsUnique = true }))
                .HasMaxLength(255);

            this.Property(user => user.AdditionalEmail)
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_AdditionalEmail") { IsUnique = true }))
                .HasMaxLength(255);

            this.Property(user => user.Phone)
                .IsRequired()
                .HasMaxLength(25);

            this.Property(user => user.NsnDsn)
                .IsRequired()
                .HasMaxLength(30);

            this.Property(user => user.Fax)
                .HasMaxLength(25);

            this.Property(user => user.Street)
                .IsRequired()
                .HasMaxLength(50);

            this.Property(user => user.HouseNo)
                .IsRequired()
                .HasMaxLength(30);

            this.Property(user => user.City)
                .IsRequired()
                .HasMaxLength(30);

            this.Property(user => user.ZipCode)
                .IsRequired()
                .HasMaxLength(10);

            this.Property(user => user.State)
                .IsRequired()
                .HasMaxLength(30);

            this.Property(user => user.Country)
                .IsRequired()
                .HasMaxLength(50);          
        }
    }
}
