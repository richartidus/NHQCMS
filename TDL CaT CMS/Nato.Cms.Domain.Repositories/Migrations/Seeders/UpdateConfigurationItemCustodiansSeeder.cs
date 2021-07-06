using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for setting <see cref="DocumentType.CreatePermission"/> on existing data.
    /// </summary>
    internal class UpdateConfigurationItemCustodiansSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConfigurationItemCustodiansSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public UpdateConfigurationItemCustodiansSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Updating Configuration Items without Custodians.
            Dictionary<string, string> natoWorkingStructureDefaultUsers = new Dictionary<string, string>()
            {
                { "Australia", "rodney.huckstadt1@defence.gov.au" },
                { "Austria", "andreas.strauss@bmlvs.gv.at" },
                { "Belgium", "erik.caers@mil.be" },
                { "Canada", "oliver.meyer@forces.gc.ca" },
                { "Czech Republic", "jelinkovan@army.cz" },
                { "Denmark", "steffen.k.olesen@mil.dk" },
                { "Finland", "pentti.jutila@mil.fi" },
                { "France", "ceam-ceildt-snc-chef.fct@def.gouv.fr" },
                { "Germany", "RuedigerGuenterBenra@bundeswehr.org" },
                { "Greece", "jdlmic@hndgs.mil.gr" },
                { "Hungary", "tamas.lokos@mil.hu" },
                { "Italy", "mauro.montagnino@am.difesa.it" },
                { "Netherlands", "ekj.v.zanten@mindef.nl" },
                { "New Zealand", "andrew.bolton@nzdf.mil.nz" },
                { "North Macedonia", "jovica.panajotovik@arm.mil.mk" },
                { "Norway", "seng@u.forsvaret.no" },
                { "Poland", "d.luczak@ron.mil.pl" },
                { "Portugal", "japereira@emfa.pt" },
                { "Romania", "lcristici@roaf.ro" },
                { "Slovakia", "ladislav.vajda@mil.sk" },
                { "Slovenia", "boris.bodlaj@mors.si" },
                { "Spain", "fructuoso@ea.mde.es" },
                { "Sweden", "goran.karlsson@fmv.se" },
                { "Switzerland", "carlo.bergamin@vtg.admin.ch" },
                { "Turkey", "MVATANDAS@tsk.tr" },
                { "United Kingdom", "adrian.reid980@mod.gov.uk" },
                { "United States", "carlos.e.correa.civ@mail.mil" },
                { "Allied Command Operations", "jaime.munoz-delgado@shape.nato.int" },
                { "Allied Command Transformation", "john.stephenson@act.nato.int" },
                { "NATO Communications and Information Agency ACT", "mark.thurston@ncia.nato.int" },
                { "NILE Program Management Office", "miguel.depablo.sp@navy.mil" },
                { "XML Support Staff", "jelle.vanzeijl@ncia.nato.int" },
                { "ITS Support Staff", "Matthew.Trivett@forces.gc.ca" },
                { "NMS Support Staff", "nick.hornsby@jcsys.co.uk" }
            };

            List<ConfigurationItem> configurationItems = DbContext.Set<ConfigurationItem>()
                .ToList();
            foreach (ConfigurationItem configurationItem in configurationItems)
            {
                if (configurationItem.Custodian == null)
                {
                    if (natoWorkingStructureDefaultUsers.ContainsKey(configurationItem.DocumentOwner.Name))
                    {
                        string defaultEmail = natoWorkingStructureDefaultUsers[configurationItem.DocumentOwner.Name];
                        IQueryable<Account> defaultAccounts = DbContext.Set<Account>()
                            .Where(account =>
                                account.User.Email == defaultEmail &&
                                account.GroupId == configurationItem.Group.Id);

                        if (defaultAccounts.Any())
                        {
                            configurationItem.Custodian = defaultAccounts.First();
                        }
                    }
                }
            }

            // Commit the changes to the database.
            DbContext.SaveChanges();
        }
    }
}
