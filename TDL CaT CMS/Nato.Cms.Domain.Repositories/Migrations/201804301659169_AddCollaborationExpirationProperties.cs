namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCollaborationExpirationProperties : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentCollaboration", "AllowToExpire", c => c.Boolean(nullable: false));
            AddColumn("dbo.DocumentCollaboration", "AwaitingOriginatorAcknowledgement", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentCollaboration", "AwaitingOriginatorAcknowledgement");
            DropColumn("dbo.DocumentCollaboration", "AllowToExpire");
        }
    }
}
