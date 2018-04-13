using System.Data.Entity;
using System.Data.Entity.Migrations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeds the roles for the
    /// </summary>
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
                role => new { role.Name },
                new AdditionalAccountRole("Secretary") { Abbreviation = "SEC", Role = AdditionalRole.Secretary },
                new AdditionalAccountRole("Chairperson") { Abbreviation = "CHP", Role = AdditionalRole.Chairperson },
                new AdditionalAccountRole("Co-Chairperson") { Abbreviation = "CCHP", Role = AdditionalRole.CoChairperson },
                new AdditionalAccountRole("Vice-Chairperson") { Abbreviation = "VCP", Role = AdditionalRole.ViceChairperson },
                new AdditionalAccountRole("Co-Vice-Chairperson") { Abbreviation = "CVCP", Role = AdditionalRole.CoViceChairperson });
        }
    }
}
