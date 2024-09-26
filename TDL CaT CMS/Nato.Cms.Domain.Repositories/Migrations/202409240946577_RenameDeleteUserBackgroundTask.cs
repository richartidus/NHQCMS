namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameDeleteUserBackgroundTask : DbMigration
    {
        public override void Up()
        {
            RenameTable("DeleteUserBackgroundTask", "UserBackgroundTask");
            RenameTable("DeleteUserDocumentCheckedOutRecord", "UserDocumentCheckedOutRecord");
            /*
            DropForeignKey("dbo.DeleteUserDocumentCheckedOutRecord", "CheckedOutDocumentId", "dbo.Document");
            DropForeignKey("dbo.DeleteUserDocumentCheckedOutRecord", "DeleteUserBackgroundTaskId", "dbo.DeleteUserBackgroundTask");
            DropForeignKey("dbo.DeleteUserBackgroundTask", "OwnerId", "dbo.User");
            DropForeignKey("dbo.DeleteUserBackgroundTask", "UserPendingDeletionId", "dbo.User");
            DropIndex("dbo.DeleteUserBackgroundTask", new[] { "OwnerId" });
            DropIndex("dbo.DeleteUserBackgroundTask", new[] { "UserPendingDeletionId" });
            DropIndex("dbo.DeleteUserDocumentCheckedOutRecord", new[] { "DeleteUserBackgroundTaskId" });
            DropIndex("dbo.DeleteUserDocumentCheckedOutRecord", new[] { "CheckedOutDocumentId" });
            CreateTable(
                "dbo.UserBackgroundTask",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OwnerId = c.Int(nullable: false),
                        UserAwaitingTaskId = c.Int(nullable: false),
                        BackgroundTaskState = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.OwnerId)
                .ForeignKey("dbo.User", t => t.UserAwaitingTaskId, cascadeDelete: true)
                .Index(t => t.OwnerId)
                .Index(t => t.UserAwaitingTaskId);

            CreateTable(
                "dbo.UserDocumentCheckedOutRecord",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserBackgroundTaskId = c.Int(nullable: false),
                        CheckedOutDocumentId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.CheckedOutDocumentId, cascadeDelete: true)
                .ForeignKey("dbo.UserBackgroundTask", t => t.UserBackgroundTaskId, cascadeDelete: true)
                .Index(t => t.UserBackgroundTaskId)
                .Index(t => t.CheckedOutDocumentId);

            DropTable("dbo.DeleteUserBackgroundTask");
            DropTable("dbo.DeleteUserDocumentCheckedOutRecord");
            */
        }

        public override void Down()
        {
            RenameTable("UserBackgroundTask", "DeleteUserBackgroundTask");
            RenameTable("UserDocumentCheckedOutRecord", "DeleteUserDocumentCheckedOutRecord");
            /*
            CreateTable(
                "dbo.DeleteUserDocumentCheckedOutRecord",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DeleteUserBackgroundTaskId = c.Int(nullable: false),
                        CheckedOutDocumentId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.DeleteUserBackgroundTask",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OwnerId = c.Int(nullable: false),
                        UserPendingDeletionId = c.Int(nullable: false),
                        BackgroundTaskState = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);

            DropForeignKey("dbo.UserBackgroundTask", "UserAwaitingTaskId", "dbo.User");
            DropForeignKey("dbo.UserBackgroundTask", "OwnerId", "dbo.User");
            DropForeignKey("dbo.UserDocumentCheckedOutRecord", "UserBackgroundTaskId", "dbo.UserBackgroundTask");
            DropForeignKey("dbo.UserDocumentCheckedOutRecord", "CheckedOutDocumentId", "dbo.Document");
            DropIndex("dbo.UserDocumentCheckedOutRecord", new[] { "CheckedOutDocumentId" });
            DropIndex("dbo.UserDocumentCheckedOutRecord", new[] { "UserBackgroundTaskId" });
            DropIndex("dbo.UserBackgroundTask", new[] { "UserAwaitingTaskId" });
            DropIndex("dbo.UserBackgroundTask", new[] { "OwnerId" });
            DropTable("dbo.UserDocumentCheckedOutRecord");
            DropTable("dbo.UserBackgroundTask");
            CreateIndex("dbo.DeleteUserDocumentCheckedOutRecord", "CheckedOutDocumentId");
            CreateIndex("dbo.DeleteUserDocumentCheckedOutRecord", "DeleteUserBackgroundTaskId");
            CreateIndex("dbo.DeleteUserBackgroundTask", "UserPendingDeletionId");
            CreateIndex("dbo.DeleteUserBackgroundTask", "OwnerId");
            AddForeignKey("dbo.DeleteUserBackgroundTask", "UserPendingDeletionId", "dbo.User", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DeleteUserBackgroundTask", "OwnerId", "dbo.User", "Id");
            AddForeignKey("dbo.DeleteUserDocumentCheckedOutRecord", "DeleteUserBackgroundTaskId", "dbo.DeleteUserBackgroundTask", "Id", cascadeDelete: true);
            AddForeignKey("dbo.DeleteUserDocumentCheckedOutRecord", "CheckedOutDocumentId", "dbo.Document", "Id", cascadeDelete: true);
            */
        }
    }
}
