namespace Nato.Cms.Data.Migrations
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
                        Start = c.DateTime(nullable: false),
                        End = c.DateTime(nullable: false),
                        Number = c.Int(nullable: false),
                        Location = c.String(),
                        Group_Id = c.Int(nullable: false),
                        Hosts_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.Group_Id, cascadeDelete: true)
                .ForeignKey("dbo.Nation", t => t.Hosts_Id)
                .Index(t => t.Group_Id)
                .Index(t => t.Hosts_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Meeting", "Hosts_Id", "dbo.Nation");
            DropForeignKey("dbo.Meeting", "Group_Id", "dbo.Group");
            DropIndex("dbo.Meeting", new[] { "Hosts_Id" });
            DropIndex("dbo.Meeting", new[] { "Group_Id" });
            DropTable("dbo.Meeting");
        }
    }
}
