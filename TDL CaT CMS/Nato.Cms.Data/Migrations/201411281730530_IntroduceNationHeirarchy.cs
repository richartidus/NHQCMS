namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using Nato.Cms.Data.Migrations.Operation;
    
    public partial class IntroduceNationHeirarchy : DbMigration
    {
        public override void Up()
        {

            this.ChangeIdentity(IdentityChange.SwitchIdentityOff, "dbo.Nation", "Id")
                .WithDependentColumn("dbo.ConfigurationItem", "CustodianId")
                .WithDependentColumn("dbo.Meeting", "HostId")
                .WithDependentColumn("dbo.ReleasabilityNations", "Nation_Id")
                .WithDependentColumn("dbo.User", "Nationality_Id");
                    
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
            
            AddForeignKey("dbo.Nation", "Id", "dbo.ParticipatingEntity", "Id");
            DropIndex("dbo.Nation", "unique_Name");
            DropIndex("dbo.Nation", "unique_Abbreviation");
            DropColumn("dbo.Nation", "Name");
            DropColumn("dbo.Nation", "Abbreviation");
            DropColumn("dbo.Nation", "Archived");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Nation", "Id", "dbo.ParticipatingEntity");
                        
            this.ChangeIdentity(IdentityChange.SwitchIdentityOn, "dbo.Nation", "Id")
              .WithDependentColumn("dbo.ConfigurationItem", "CustodianId")
              .WithDependentColumn("dbo.Meeting", "HostId")
              .WithDependentColumn("dbo.ReleasabilityNations", "Nation_Id")
              .WithDependentColumn("dbo.User", "Nationality_Id");
            
            
            AddColumn("dbo.Nation", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.Nation", "Abbreviation", c => c.String(nullable: false, maxLength: 3));
            AddColumn("dbo.Nation", "Name", c => c.String(nullable: false, maxLength: 60));
            
  
            
                     
            
            DropIndex("dbo.Nation", new[] { "Id" });
            DropIndex("dbo.ParticipatingEntity", "unique_name");
            DropIndex("dbo.ParticipatingEntity", "unique_Abbreviation");

            DropTable("dbo.ParticipatingEntity");
            CreateIndex("dbo.Nation", "Abbreviation", unique: true, name: "unique_Abbreviation");
            CreateIndex("dbo.Nation", "Name", unique: true, name: "unique_Name");
           
        }
    }
}
