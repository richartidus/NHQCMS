namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCollaboratorsToCollaboration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Collaborators",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CollaborationRight = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        User_Id = c.Int(),
                        DocumentCollaboration_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id)
                .ForeignKey("dbo.DocumentCollaborations", t => t.DocumentCollaboration_Id)
                .Index(t => t.User_Id)
                .Index(t => t.DocumentCollaboration_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Collaborators", "DocumentCollaboration_Id", "dbo.DocumentCollaborations");
            DropForeignKey("dbo.Collaborators", "User_Id", "dbo.User");
            DropIndex("dbo.Collaborators", new[] { "DocumentCollaboration_Id" });
            DropIndex("dbo.Collaborators", new[] { "User_Id" });
            DropTable("dbo.Collaborators");
        }
    }
}
