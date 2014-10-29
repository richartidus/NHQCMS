using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between User entity type and database
    /// </summary>
    class UserMap : EntityTypeConfiguration<User>
    {
        public UserMap()
        {
            ToTable("User");           
            HasKey(user => user.Id);

            Property(user => user.LastName)
                .IsRequired()
                .HasMaxLength(30);

            Property(user => user.FirstName)
                .IsRequired()
                .HasMaxLength(30);

            Property(user => user.Organisation)
                .IsRequired()
                .HasMaxLength(30);

            Property(user => user.Position)
                .IsRequired()
                .HasMaxLength(50);

            Property(user => user.Email)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Email") { IsUnique = true }))
                .HasMaxLength(255);

            Property(user => user.AdditionalEmail)
                .HasMaxLength(255);

            Property(user => user.Phone)
                .IsRequired()
                .HasMaxLength(25);

            Property(user => user.NsnDsn)
                .IsRequired()
                .HasMaxLength(8);

            Property(user => user.Fax)
                .HasMaxLength(25);

            Property(user => user.Street)
                .IsRequired()
                .HasMaxLength(50);

            Property(user => user.HouseNo)
                .HasMaxLength(30);

            Property(user => user.City)
                .IsRequired()
                .HasMaxLength(30);

            Property(user => user.ZipCode)
                .IsRequired()
                .HasMaxLength(10);

            Property(user => user.State)
                .IsRequired()
                .HasMaxLength(30);

            Property(user => user.Country)
                .IsRequired()
                .HasMaxLength(50);

            Property(user => user.Status)
                .IsRequired();

            Property(user => user.AspNetMembershipId)
                .IsRequired();
        }
    }
}
