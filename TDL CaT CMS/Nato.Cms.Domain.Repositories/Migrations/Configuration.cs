using System.Data.Entity.Migrations;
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
            // Seed initial data.
            new InitialDataSeeder(context).Seed();

            // Seed additional compressed archive file type.
            new AddArchiveFileTypeSeeder(context).Seed();

            // Seed unset Position values on RecordActionComment.
            new UpdateUnsetCommentPositionSeeder(context).Seed();

            // Seed null MeetingRaisedAt values on BaseAgendaItemElements.
            new SetNullMeetingRaisedAtSeeder<BaseAction>(context).Seed();
            new SetNullMeetingRaisedAtSeeder<BaseActionItem>(context).Seed();
            new SetNullMeetingRaisedAtSeeder<BaseReference>(context).Seed();

            // Set sequence number on documents if not yet set.
            new SetSequenceNumberSeeder(context).Seed();

            // Set information paper/presentation to allow all to create, if not yet set.
            new UpdateDocumentTypeSeeder(context).Seed();

            // Set create permissions on existing document types.
            new UpdateDocumentTypeCreatePermissionSeeder(context).Seed();

            // Remove Originators Choice releasability.
            new RemoveOriginatorsChoiceReleasability(context).Seed();

            // Seed unset Position values on Classifications.
            new UpdateUnsetClassificationPositionSeeder(context).Seed();

            // Set Additional Account Roles.
            new AddAdditionalAccountRolesSeeder(context).Seed();

            // Creates Public classification if it doesn't already exist.
            new PublicClassificationSeeder(context).Seed();

            // Set classifications to NATO Unclassified for all meetings by default.
            new AddClassificationToMeetingSeeder(context).Seed();

            // Converts old implementations of MeetingAttendees to the new implementation of MeetingAttendees.
            new SetMeetingAttendeeSeeder(context).Seed();

            // Set 'None' releasability to include all Nations and Communities.
            new SetNoneReleasabilityToIncludeAllCommunitiesAndNationsSeeder(context).Seed();

            // Sets ActionOfficersNotified to true by default.
            new SetActionOfficersNotifiedToTrueSeeder(context).Seed();

            // Fixes duplicate positions on RecordActionComments.
            new FixRecordActionCommentPositionsSeeder(context).Seed();

            // Sets all base actions to inherit Releasability and Classification from Meeting.
            new SetActionsToInheritMeetingsSecuritySeeder(context).Seed();

            // Creates view configurations for every ImsDocument that don't have one.
            new CreateViewConfigurationForEveryImsDocumentSeeder(context).Seed();

            // Removes super user status from users who do not meet the requirements to have super user status.
            new RemoveSuperUserStatusFromNonNhqc3sSupportStaffUsersSeeder(context).Seed();

            // Updates the Document Prefix in Groups for AC/322 documents.
            new UpdateGroupDocumentPrefixSeeder(context).Seed();

            // Updating Configuration Items without Custodians.
            new UpdateConfigurationItemCustodiansSeeder(context).Seed();
        }
    }
}
