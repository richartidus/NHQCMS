using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeds the roles for <see cref="AdditionalAccountRole"/> document owner.
    /// </summary>
    /// <remarks>Migrates <see cref="AdditionalRole"/> values, to be removed once deployed to the live system.</remarks>
    internal class AddAdditionalAccountRolesSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddAdditionalAccountRolesSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">The context to seed.</param>
        public AddAdditionalAccountRolesSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            DbContext.Set<AdditionalAccountRole>().AddOrUpdate(
                role => role.Name,
                new AdditionalAccountRole("Chairperson") { Abbreviation = "CHP", Role = AdditionalRole.Chairperson },
                new AdditionalAccountRole("Co-Chairperson") { Abbreviation = "CCHP", Role = AdditionalRole.CoChairperson },
                new AdditionalAccountRole("Vice-Chairperson") { Abbreviation = "VCP", Role = AdditionalRole.ViceChairperson },
                new AdditionalAccountRole("Co-Vice-Chairperson") { Abbreviation = "CVCP", Role = AdditionalRole.CoViceChairperson },
                new AdditionalAccountRole("Secretary") { Abbreviation = "SEC", Role = AdditionalRole.Secretary });

            DbContext.SaveChanges();

            UpdateAdditionalAccountRoles();
        }

        /// <summary>
        /// Update the <see cref="Account"/> entities to use the <see cref="AddAdditionalAccountRole"/> relationship,
        /// rather than the <see cref="AdditionalRole"/> property.
        /// </summary>
        private void UpdateAdditionalAccountRoles()
        {
            // Update the Account to now use the additional role.
            var accounts = DbContext.Set<Account>().Where(m => m.AdditionalRole.HasValue && m.AdditionalAccountRole == null).ToList();
            foreach (var account in accounts)
            {
                account.AdditionalAccountRole = DbContext.Set<AdditionalAccountRole>().SingleOrDefault(role => role.Role == account.AdditionalRole.Value);
                account.AdditionalRole = null;
            }

            DbContext.SaveChanges();
        }
    }
}
