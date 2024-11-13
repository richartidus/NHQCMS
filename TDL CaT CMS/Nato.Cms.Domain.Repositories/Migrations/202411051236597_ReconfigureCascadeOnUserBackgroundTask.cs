namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ReconfigureCascadeOnUserBackgroundTask : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UserBackgroundTask", "OwnerId", "dbo.User");
            DropForeignKey("dbo.UserBackgroundTask", "UserAwaitingTaskId", "dbo.User");
            AddForeignKey("dbo.UserBackgroundTask", "OwnerId", "dbo.User", "Id", cascadeDelete: true);
            AddForeignKey("dbo.UserBackgroundTask", "UserAwaitingTaskId", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserBackgroundTask", "UserAwaitingTaskId", "dbo.User");
            DropForeignKey("dbo.UserBackgroundTask", "OwnerId", "dbo.User");
            AddForeignKey("dbo.UserBackgroundTask", "UserAwaitingTaskId", "dbo.User", "Id", cascadeDelete: true);
            AddForeignKey("dbo.UserBackgroundTask", "OwnerId", "dbo.User", "Id");
        }
    }
}
