namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateBackgroundTaskKeysindexes : DbMigration
    {
        public override void Up()
        {
            // UserBackgroundTask
            // This is solely for the purpose of renaming the keys
            DropForeignKey("dbo.UserBackgroundTask", "FK_dbo.DeleteUserBackgroundTask_dbo.User_OwnerId");
            DropForeignKey("dbo.UserBackgroundTask", "FK_dbo.DeleteUserBackgroundTask_dbo.User_UserPendingDeletionId");
            // UserDocumentCheckedOutRecord
            DropForeignKey("dbo.UserDocumentCheckedOutRecord", "FK_dbo.DeleteUserDocumentCheckedOutRecord_dbo.DeleteUserBackgroundTask_DeleteUserBackgroundTaskId");
            DropForeignKey("dbo.UserDocumentCheckedOutRecord", "FK_dbo.DeleteUserDocumentCheckedOutRecord_dbo.Document_CheckedOutDocumentId");

            DropPrimaryKey("dbo.UserBackgroundTask", "PK_dbo.DeleteUserBackgroundTask");
            AddPrimaryKey("dbo.UserBackgroundTask", "Id", "PK_dbo.UserBackgroundTask");

            AddForeignKey("dbo.UserBackgroundTask", "OwnerId", "dbo.User", "Id");
            AddForeignKey("dbo.UserBackgroundTask", "UserAwaitingTaskId", "dbo.User", "Id", cascadeDelete: true);

            RenameIndex("dbo.UserBackgroundTask", "IX_UserPendingDeletionId", "IX_UserAwaitingTaskId");

            // UserDocumentCheckedOutRecord
            // This is solely for the purpose of renaming the keys
            DropPrimaryKey("dbo.UserDocumentCheckedOutRecord", "PK_dbo.DeleteUserDocumentCheckedOutRecord");
            AddPrimaryKey("dbo.UserDocumentCheckedOutRecord", "Id", "PK_dbo.UserDocumentCheckedOutRecord");

            AddForeignKey("dbo.UserDocumentCheckedOutRecord", "UserBackgroundTaskId", "dbo.UserBackgroundTask", "Id", cascadeDelete: true);
            AddForeignKey("dbo.UserDocumentCheckedOutRecord", "CheckedOutDocumentId", "dbo.Document", "Id", cascadeDelete: true);

            RenameIndex("dbo.UserDocumentCheckedOutRecord", "IX_DeleteUserBackgroundTaskId", "IX_UserBackgroundTaskId");
        }

        public override void Down()
        {
            // there's little value to providing a down method here unless there's a requirement to rollback beyond 202409240946577_RenameDeleteUserBackgroundTask.cs.
            // If this is the case, a migration similar to this should be implemented on the renamed entities.
        }
    }
}
