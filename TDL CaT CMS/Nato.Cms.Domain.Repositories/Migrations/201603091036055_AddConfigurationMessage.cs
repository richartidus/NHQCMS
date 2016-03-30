namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddConfigurationMessage : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CollaborationMessage",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Message = c.String(nullable: false, maxLength: 254),
                        TimeSubmitted = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Author_Id = c.Int(nullable: false),
                        Collaboration_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.Author_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentCollaborations", t => t.Collaboration_Id, cascadeDelete: true)
                .Index(t => t.Author_Id)
                .Index(t => t.Collaboration_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CollaborationMessage", "Collaboration_Id", "dbo.DocumentCollaborations");
            DropForeignKey("dbo.CollaborationMessage", "Author_Id", "dbo.User");
            DropIndex("dbo.CollaborationMessage", new[] { "Collaboration_Id" });
            DropIndex("dbo.CollaborationMessage", new[] { "Author_Id" });
            DropTable("dbo.CollaborationMessage");
        }
    }
}
