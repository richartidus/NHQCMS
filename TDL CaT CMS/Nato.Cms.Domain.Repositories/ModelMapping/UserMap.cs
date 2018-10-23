using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between User entity type and database
    /// </summary>
    internal class UserMap : EntityTypeConfiguration<User>
    {
        public UserMap()
        {
            ToTable(nameof(User));

            HasKey(user => user.Id);

            Property(user => user.LastName)
                .IsRequired()
                .HasMaxLength(User.NameMaxLength);

            Property(user => user.FirstName)
                .IsRequired()
                .HasMaxLength(User.NameMaxLength);

            Property(user => user.Status)
                .IsRequired();

            Property(user => user.Organisation)
                .IsRequired()
                .HasMaxLength(User.NameMaxLength);

            Property(user => user.Position)
                .IsRequired()
                .HasMaxLength(User.NameMaxLength);

            Property(user => user.Email)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Email") { IsUnique = false }))
                .HasMaxLength(255);

            Property(user => user.AdditionalEmail)
                .HasMaxLength(255);

            Property(user => user.Phone)
                .IsRequired()
                .HasMaxLength(User.PhoneMaxLength);

            Property(user => user.NsnDsn)
                .HasMaxLength(User.PhoneMaxLength);

            Property(user => user.Fax)
                .HasMaxLength(User.PhoneMaxLength);

            Property(user => user.AddressLine1)
                .HasMaxLength(User.AddressMaxLength);

            Property(user => user.AddressLine2)
                .HasMaxLength(User.AddressMaxLength);

            Property(user => user.AddressLine3)
                .HasMaxLength(User.AddressMaxLength);

            Property(user => user.City)
                .IsRequired()
                .HasMaxLength(User.AddressMaxLength);

            Property(user => user.ZipCode)
                .IsRequired()
                .HasMaxLength(User.AddressMaxLength);

            Property(user => user.State)
                .HasMaxLength(User.AddressMaxLength);

            Property(user => user.AspNetMembershipId)
                .IsOptional();

            Property(user => user.SuperUser)
                .IsRequired();

            HasOptional(user => user.NatoGrade);
        }
    }
}
