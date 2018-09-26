using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for removing super user status from users who do not meet the requirements to have super user status.
    /// </summary>
    internal class RemoveSuperUserStatusFromNonNhqc3sSupportStaffUsersSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveSuperUserStatusFromNonNhqc3sSupportStaffUsersSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public RemoveSuperUserStatusFromNonNhqc3sSupportStaffUsersSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            var allUsers = DbContext
                .Set<User>()
                .ToList();

            // Only run seeder if there are users with super user status who do not meet the requirements.
            if (allUsers.Any(user => user.SuperUser == true &&
            (user.AssociatedBody == null || user.AssociatedBody is SupportStaff == false || user.Organisation != "NHQC3S" )))
            {
                var superUsers = allUsers.Where(user => user.SuperUser == true).ToList();
                foreach (var user in superUsers)
                {
                    user.SuperUser = user.AssociatedBody is SupportStaff &&
                        user.Organisation == "NHQC3S";
                }

                DbContext.SaveChanges();
            }
        }
    }
}
