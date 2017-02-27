using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories.Migrations.Operation;
using Nato.Cms.Domain.Repositories.Migrations.Seeders;

namespace Nato.Cms.Domain.Repositories.Migrations
{
    /// <summary>
    /// Configuration relating to the use of migrations for a given model.
    /// </summary>
    internal sealed class Configuration : DbMigrationsConfiguration<CmsDbContext>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Configuration"/> class.
        /// </summary>
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Nato.Cms.Domain.Repositories.CmsDbContext";
            SetSqlGenerator("System.Data.SqlClient", new IdentityChangeMigrationSqlGenerator());
        }

        /// <summary>
        /// Seeds the database.
        /// </summary>
        /// <param name="context">The database context to use.</param>
        protected override void Seed(CmsDbContext context)
        {
            // Add initial Military Services to DB.
            context.Set<MilitaryService>().AddOrUpdate(
                service => service.Id,
                new MilitaryService("Air Force", "AF", 1),
                new MilitaryService("Army", "AR", 2),
                new MilitaryService("Coast Guard", "CG", 3),
                new MilitaryService("Marine", "MA", 4),
                new MilitaryService("Navy", "NA", 5));

            // Add initial NATO Office Symbols to DB.
            context.Set<OfficeSymbol>().AddOrUpdate(
                symbol => symbol.Id,
                new OfficeSymbol("CMC", 1),
                new OfficeSymbol("CMC-DCMC", 2),
                new OfficeSymbol("IMS-OPS", 3),
                new OfficeSymbol("IMS-O&P-COB", 4),
                new OfficeSymbol("IMS-O&P-DD", 5),
                new OfficeSymbol("IMAS-CS-CPPB-P&PS", 6),
                new OfficeSymbol("IMS-L&R-I&FB-FS", 7),
                new OfficeSymbol("IMS-L&R-I&FB-IS", 8),
                new OfficeSymbol("IMS-L&R-MB-PES", 9),
                new OfficeSymbol("IMS-EXCO", 10),
                new OfficeSymbol("IMS-INT-DSS", 11),
                new OfficeSymbol("IMS-L&R-MED", 12),
                new OfficeSymbol("IMS-DGIMS", 13),
                new OfficeSymbol("IMS-CMC", 14),
                new OfficeSymbol("NHQC3S-EXCO", 15),
                new OfficeSymbol("NHQC3S-ISB", 16),
                new OfficeSymbol("NHQC3S-SC3IB", 17),
                new OfficeSymbol("NHQC3S-IACDB", 18),
                new OfficeSymbol("NHQC3S-ORPB", 19),
                new OfficeSymbol("NHQC3S-PPAB", 20));

            context.Set<FileType>().AddOrUpdate(
                fileType => new { fileType.Extension, fileType.ContentType },
                new FileType("Compressed Archive", "zip", "application/x-zip-compressed"));

            UpdateUnsetCommentPositions(context);

            // Seed null MeetingRaisedAt values on BaseAgendaItemElements.
            new SetNullMeetingRaisedAtSeeder<BaseAction>(context).Seed();
            new SetNullMeetingRaisedAtSeeder<BaseActionItem>(context).Seed();
            new SetNullMeetingRaisedAtSeeder<BaseReference>(context).Seed();
        }

        /// <summary>
        /// Check for and update any <see cref="RecordActionComment"/> entities that have an unset position (0).
        /// </summary>
        /// <param name="context">Database context to check.</param>
        /// <remarks>
        /// Entities can have an unset position since a migration can add the Position column with existing data. This
        /// column is required and cannot be set to null, so EF adds a default value of 0.
        /// </remarks>
        private static void UpdateUnsetCommentPositions(DbContext context)
        {
            const int unsetPositionValue = 0;

            // Look for any comments with a Position of 0 and group by the entity they belong to.
            var unsetCommentContexts = context
                .Set<RecordActionComment>()
                .Where(comment => comment.Position == unsetPositionValue)
                .OrderBy(comment => comment.Id)
                .ToList()
                .GroupBy(comment => comment.PositionContext.Id);

            foreach (var unsetCommentContext in unsetCommentContexts)
            {
                // Find the current highest comment position (usually 0, but do this check in case any unset positions
                // have become mixed in with set positions).
                var highestPosition = unsetCommentContext.Max(comment => comment.Position);

                // Loop through each comment and set its position up by 1.
                foreach (var comment in unsetCommentContext)
                {
                    highestPosition++;
                    comment.Position = highestPosition;
                }
            }

            // Commit the changes to the database.
            context.SaveChanges();
        }
    }
}
