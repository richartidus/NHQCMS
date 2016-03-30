namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserWhoStartedCollaborationToDocumentCollaboration : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentCollaborations", "OriginatorUser_Id", c => c.Int());
            CreateIndex("dbo.DocumentCollaborations", "OriginatorUser_Id");
            AddForeignKey("dbo.DocumentCollaborations", "OriginatorUser_Id", "dbo.User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DocumentCollaborations", "OriginatorUser_Id", "dbo.User");
            DropIndex("dbo.DocumentCollaborations", new[] { "OriginatorUser_Id" });
            DropColumn("dbo.DocumentCollaborations", "OriginatorUser_Id");
        }
    }
}
