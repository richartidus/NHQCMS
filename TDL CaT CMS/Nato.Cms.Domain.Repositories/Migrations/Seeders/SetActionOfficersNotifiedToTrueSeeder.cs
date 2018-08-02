using System;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that sets ActionOfficersNotified to true by default unless the document is nearing the end of comment or silence procedure.
    /// </summary>
    internal class SetActionOfficersNotifiedToTrueSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetActionOfficersNotifiedToTrueSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public SetActionOfficersNotifiedToTrueSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perm the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            if (DbContext.Set<ImsDocument>().Any(x => x.ActionOfficersNotified == true) == false)
            {
                var lowTimeThreshold = DateTime.UtcNow.AddDays(-1);

                // Gets all the ImsDocuments that aren't nearing their respective end of comment or silence procedure.
                var oldDocuments = DbContext
                    .Set<ImsDocument>()
                    .Where(doc => doc.ActionOfficersNotified == false
                    && doc.EndOfCommentOrSilence < lowTimeThreshold)
                    .ToList();

                oldDocuments.ForEach(doc => doc.ActionOfficersNotified = true);

                DbContext.SaveChanges();
            }
        }
    }
}
