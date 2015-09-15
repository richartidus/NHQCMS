namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class VotingAssociation : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.VotingAssociations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        VotingAssociationDate = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Meeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id)
                .Index(t => t.Meeting_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.VotingAssociations", "Meeting_Id", "dbo.Meeting");
            DropIndex("dbo.VotingAssociations", new[] { "Meeting_Id" });
            DropTable("dbo.VotingAssociations");
        }
    }
}
