namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMeetingDetails : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Meeting",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Start = c.DateTime(nullable: false, storeType: "date"),
                        End = c.DateTime(nullable: false, storeType: "date"),
                        Number = c.Int(nullable: false),
                        Location = c.String(),
                        HostId = c.Int(nullable: false),
                        GroupId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.GroupId, cascadeDelete: true)
                .ForeignKey("dbo.Nation", t => t.HostId, cascadeDelete: true)
                .Index(t => t.HostId)
                .Index(t => t.GroupId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Meeting", "HostId", "dbo.Nation");
            DropForeignKey("dbo.Meeting", "GroupId", "dbo.Group");
            DropIndex("dbo.Meeting", new[] { "GroupId" });
            DropIndex("dbo.Meeting", new[] { "HostId" });
            DropTable("dbo.Meeting");
        }
    }
}
