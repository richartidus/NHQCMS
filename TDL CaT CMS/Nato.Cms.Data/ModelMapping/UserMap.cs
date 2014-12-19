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
                .HasMaxLength(User.NAME_MAX_LENGTH);

            Property(user => user.FirstName)
                .IsRequired()
                .HasMaxLength(User.NAME_MAX_LENGTH);

            Property(user => user.Status)
                .IsRequired();

            Property(user => user.Organisation)
                .IsRequired()
                .HasMaxLength(User.NAME_MAX_LENGTH);

            Property(user => user.Position)
                .IsRequired()
                .HasMaxLength(User.NAME_MAX_LENGTH);

            Property(user => user.Email)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Email") { IsUnique = true }))
                .HasMaxLength(255);

            Property(user => user.AdditionalEmail)
                .HasMaxLength(255);

            Property(user => user.Phone)
                .IsRequired()
                .HasMaxLength(User.PHONE_MAX_LENGTH);

            Property(user => user.NsnDsn)
                .HasMaxLength(User.NSN_MAX_LENGTH);

            Property(user => user.Fax)
                .HasMaxLength(User.PHONE_MAX_LENGTH);

            Property(user => user.AdditionalAddressInfo)
                .HasMaxLength(User.ADDRESS_MAX_LENGTH);

            Property(user => user.Street)
                .IsRequired()
                .HasMaxLength(User.ADDRESS_MAX_LENGTH);

            Property(user => user.HouseNo)
                .HasMaxLength(User.ADDRESS_MAX_LENGTH);

            Property(user => user.City)
                .IsRequired()
                .HasMaxLength(User.ADDRESS_MAX_LENGTH);

            Property(user => user.ZipCode)
                .IsRequired()
                .HasMaxLength(User.ADDRESS_MAX_LENGTH);

            Property(user => user.State)
                .IsRequired()
                .HasMaxLength(User.ADDRESS_MAX_LENGTH);

            Property(user => user.AspNetMembershipId)
                .IsRequired();

            Property(user => user.SuperUser)
                .IsRequired();
        }
    }
}
