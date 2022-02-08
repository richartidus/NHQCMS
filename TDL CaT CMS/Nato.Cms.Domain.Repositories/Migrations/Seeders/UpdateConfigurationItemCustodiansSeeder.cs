using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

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
            List<User> selectedUsers = new List<User>();

            List<ConfigurationItem> configurationItems = DbContext.Set<ConfigurationItem>()
                .ToList();
            foreach (ConfigurationItem configurationItem in configurationItems)
            {
                if (configurationItem.Custodian == null)
                {
                    selectedUsers.Clear();

                    // Retrieve all accounts that are associated with the group
                    IQueryable<User> groupUser = DbContext.Set<User>()
                        .Where(user => Convert.ToInt16(user.GetActiveGroups()) == configurationItem.Group.Id)
                        .Where(user => user.Archived == false);

                    //// Retrieve all the accounts with the associated additional acount roles
                    //var additionalAccountRoleAccounts = DbContext.Set<AdditionalAccountRole>()
                    //    .Where(additionalAccountRole =>
                    //        additionalAccountRole.Id == configurationItem.DocumentOwner.Id &&
                    //        additionalAccountRole.Archived == false)
                    //    .Join(
                    //        groupAccounts,
                    //        additionalAccountRole => additionalAccountRole.Id,
                    //        groupAccount => groupAccount.AdditionalAccountRole.Id,
                    //        (additionalAccountRole, groupAccount) => new { additionalAccountRole, groupAccount })
                    //    .ToList();

                    //// Retrieve all the accounts with associated multinational organisations
                    //var multinationalOrganisationAccounts = DbContext.Set<MultinationalOrganisation>()
                    //    .Where(multinationalOrganisation =>
                    //        multinationalOrganisation.Id == configurationItem.DocumentOwner.Id &&
                    //        multinationalOrganisation.Archived == false)
                    //    .Join(
                    //        groupAccounts,
                    //        multinationalOrganisation => multinationalOrganisation.Id,
                    //        groupAccount => groupAccount.User.AssociatedBody.Id,
                    //        (multinationalOrganisation, groupAccount) => new { multinationalOrganisation, groupAccount })
                    //    .ToList();

                    // Retrieve all the accounts with the associated nations
                    var nationUsers = DbContext.Set<Nation>()
                        .Where(nation =>
                            nation.Id == configurationItem.DocumentOwner.Id &&
                            nation.Archived == false)
                        .Join(
                            groupAccounts,
                            nation => nation.Id,
                            groupAccount => groupAccount.User.Nationality.Id,
                            (nation, groupAccount) => new { nation, groupAccount })
                        .ToList();

                    // Retrieve all the accounts with the associated NATO bodies
                    var natoBodyAccounts = DbContext.Set<NatoBody>()
                        .Where(natoBody =>
                            natoBody.Id == configurationItem.DocumentOwner.Id &&
                            natoBody.Archived == false)
                        .Join(
                            groupAccounts,
                            natoBody => natoBody.Id,
                            groupAccount => groupAccount.User.AssociatedBody.Id,
                            (natoBody, groupAccount) => new { natoBody, groupAccount })
                        .ToList();

                    // Retrieve all the accounts with associated support staff
                    var supportStaffAccounts = DbContext.Set<SupportStaff>()
                        .Where(supportStaff =>
                            supportStaff.Id == configurationItem.DocumentOwner.Id &&
                            supportStaff.Archived == false)
                        .Join(
                            groupAccounts,
                            supportStaff => supportStaff.Id,
                            groupAccount => groupAccount.User.AssociatedBody.Id,
                            (supportStaff, groupAccount) => new { supportStaff, groupAccount })
                        .ToList();

                    // Select all the HoDs associated with additional acount roles
                    if (additionalAccountRoleAccounts.Any())
                    {
                        selectedAccounts.AddRange(additionalAccountRoleAccounts
                            .Where(additionalAccountRoleAccount => additionalAccountRoleAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                            .Select(additionalAccountRoleAccount => additionalAccountRoleAccount.groupAccount)
                            .ToList());
                    }

                    // Select all the multinational organisations
                    if (multinationalOrganisationAccounts.Any())
                    {
                        selectedAccounts.AddRange(multinationalOrganisationAccounts
                            .Select(multinationalOrganisationAccount => multinationalOrganisationAccount.groupAccount)
                            .ToList());
                    }

                    // Select all the HoDs associated with nations
                    if (nationAccounts.Any())
                    {
                        selectedAccounts.AddRange(nationAccounts
                            .Where(nationAccount => nationAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                            .Select(nationAccount => nationAccount.groupAccount)
                            .ToList());
                    }

                    // Select all the HoDs associated with NATO bodies
                    if (natoBodyAccounts.Any())
                    {
                        selectedAccounts.AddRange(natoBodyAccounts
                            .Where(natoBodyAccount => natoBodyAccount.groupAccount.Role == AccountRole.HeadOfDelegation)
                            .Select(natoBodyAccount => natoBodyAccount.groupAccount)
                            .ToList());
                    }

                    // Select all the support staff
                    if (supportStaffAccounts.Any())
                    {
                        selectedAccounts.AddRange(supportStaffAccounts
                            .Select(supportStaffAccount => supportStaffAccount.groupAccount)
                            .ToList());
                    }

                    if (selectedAccounts.Count == 1)
                    {
                        configurationItem.Custodian = selectedAccounts.First();
                    }
                }
            }

            // Commit the changes to the database.
            DbContext.SaveChanges();
        }
    }
}
