using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for updating document prefixes.
    /// </summary>
    internal class UpdateGroupDocumentPrefixSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGroupDocumentPrefixSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public UpdateGroupDocumentPrefixSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            foreach (var group in DbContext.Set<Group>().AsEnumerable())
            {
                switch (group.Name)
                {
                    case "C3 Board":
                        group.DocumentPrefix = "C3B";
                        break;

                    case "CaP/1 CIS":
                        group.DocumentPrefix = "CP/1";
                        break;

                    case "CaP/2 Nav/Ident":
                        group.DocumentPrefix = "CP/2";
                        break;

                    case "CaP/3 Civ/Mil Spectrum":
                        group.DocumentPrefix = "CP/3";
                        break;

                    case "CaP/4 IA & Cyber Defence":
                        group.DocumentPrefix = "CP/4";
                        break;
                }
            }

            DbContext.SaveChanges();
        }
    }
}
