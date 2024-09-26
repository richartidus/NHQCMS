namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameBackgroundTaskColumns : DbMigration
    {
        public override void Up()
        {
            RenameColumn("UserBackgroundTask", "UserPendingDeletionId", "UserAwaitingTaskId");
            RenameColumn("UserDocumentCheckedOutRecord", "DeleteUserBackgroundTaskId", "UserBackgroundTaskId");
        }

        public override void Down()
        {
            RenameColumn("UserBackgroundTask", "UserAwaitingTaskId", "UserPendingDeletionId");
            RenameColumn("UserDocumentCheckedOutRecord", "UserBackgroundTaskId", "DeleteUserBackgroundTaskId");
        }
    }
}
