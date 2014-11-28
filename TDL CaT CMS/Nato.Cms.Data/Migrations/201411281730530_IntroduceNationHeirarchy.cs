namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IntroduceNationHeirarchy : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.Nation");
            DropForeignKey("dbo.Meeting", "HostId", "dbo.Nation");
            DropForeignKey("dbo.ReleasabilityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.User", "Nationality_Id", "dbo.Nation");
            DropIndex("dbo.Nation", "unique_Name");
            DropIndex("dbo.Nation", "unique_Abbreviation");
            DropPrimaryKey("dbo.Nation");
            CreateTable(
                "dbo.ParticipatingEntity",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Abbreviation = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 60),
                        Type = c.Byte(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Abbreviation, unique: true, name: "unique_Abbreviation")
                .Index(t => t.Name, unique: true, name: "unique_name");
            
            AlterColumn("dbo.Nation", "Id", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.Nation", "Id");
            CreateIndex("dbo.Nation", "Id");
            AddForeignKey("dbo.Nation", "Id", "dbo.ParticipatingEntity", "Id");
            AddForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.Nation", "Id");
            AddForeignKey("dbo.Meeting", "HostId", "dbo.Nation", "Id");
            AddForeignKey("dbo.ReleasabilityNations", "Nation_Id", "dbo.Nation", "Id", cascadeDelete: true);
            AddForeignKey("dbo.User", "Nationality_Id", "dbo.Nation", "Id");
            DropColumn("dbo.Nation", "Name");
            DropColumn("dbo.Nation", "Abbreviation");
            DropColumn("dbo.Nation", "Archived");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Nation", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Nation", "Abbreviation", c => c.String(nullable: false, maxLength: 3));
            AddColumn("dbo.Nation", "Name", c => c.String(nullable: false, maxLength: 60));
            DropForeignKey("dbo.User", "Nationality_Id", "dbo.Nation");
            DropForeignKey("dbo.ReleasabilityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.Meeting", "HostId", "dbo.Nation");
            DropForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.Nation");
            DropForeignKey("dbo.Nation", "Id", "dbo.ParticipatingEntity");
            DropIndex("dbo.Nation", new[] { "Id" });
            DropIndex("dbo.ParticipatingEntity", "unique_name");
            DropIndex("dbo.ParticipatingEntity", "unique_Abbreviation");
            DropPrimaryKey("dbo.Nation");
            AlterColumn("dbo.Nation", "Id", c => c.Int(nullable: false, identity: true));
            DropTable("dbo.ParticipatingEntity");
            AddPrimaryKey("dbo.Nation", "Id");
            CreateIndex("dbo.Nation", "Abbreviation", unique: true, name: "unique_Abbreviation");
            CreateIndex("dbo.Nation", "Name", unique: true, name: "unique_Name");
            AddForeignKey("dbo.User", "Nationality_Id", "dbo.Nation", "Id");
            AddForeignKey("dbo.ReleasabilityNations", "Nation_Id", "dbo.Nation", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Meeting", "HostId", "dbo.Nation", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.Nation", "Id", cascadeDelete: true);
        }
    }
}
