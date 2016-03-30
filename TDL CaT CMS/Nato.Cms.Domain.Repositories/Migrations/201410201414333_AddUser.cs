namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUser : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LastName = c.String(nullable: false, maxLength: 30),
                        FirstName = c.String(nullable: false, maxLength: 30),
                        Organisation = c.String(nullable: false, maxLength: 30),
                        Position = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 255),
                        AdditionalEmail = c.String(maxLength: 255),
                        Phone = c.String(nullable: false, maxLength: 25),
                        NsnDsn = c.String(nullable: false, maxLength: 30),
                        Fax = c.String(maxLength: 25),
                        AdditionalAddressInfo = c.String(),
                        Street = c.String(nullable: false, maxLength: 50),
                        HouseNo = c.String(nullable: false, maxLength: 5),
                        City = c.String(nullable: false, maxLength: 30),
                        ZipCode = c.String(nullable: false, maxLength: 10),
                        State = c.String(nullable: false, maxLength: 30),
                        Country = c.String(nullable: false, maxLength: 50),
                        Nationality_Id = c.Int(),
                        NatoRankTitle_Id = c.Int(),
                        Service_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Nation", t => t.Nationality_Id)
                .ForeignKey("dbo.NatoRankTitle", t => t.NatoRankTitle_Id)
                .ForeignKey("dbo.Service", t => t.Service_Id)
                .Index(t => t.Email, unique: true, name: "unique_Email")
                .Index(t => t.AdditionalEmail, unique: true, name: "unique_AdditionalEmail")
                .Index(t => t.Nationality_Id)
                .Index(t => t.NatoRankTitle_Id)
                .Index(t => t.Service_Id);
            
            CreateTable(
                "dbo.UserGroups",
                c => new
                    {
                        User_Id = c.Int(nullable: false),
                        Group_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.User_Id, t.Group_Id })
                .ForeignKey("dbo.User", t => t.User_Id, cascadeDelete: true)
                .ForeignKey("dbo.Group", t => t.Group_Id, cascadeDelete: true)
                .Index(t => t.User_Id)
                .Index(t => t.Group_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "Service_Id", "dbo.Service");
            DropForeignKey("dbo.User", "NatoRankTitle_Id", "dbo.NatoRankTitle");
            DropForeignKey("dbo.User", "Nationality_Id", "dbo.Nation");
            DropForeignKey("dbo.UserGroups", "Group_Id", "dbo.Group");
            DropForeignKey("dbo.UserGroups", "User_Id", "dbo.User");
            DropIndex("dbo.UserGroups", new[] { "Group_Id" });
            DropIndex("dbo.UserGroups", new[] { "User_Id" });
            DropIndex("dbo.User", new[] { "Service_Id" });
            DropIndex("dbo.User", new[] { "NatoRankTitle_Id" });
            DropIndex("dbo.User", new[] { "Nationality_Id" });
            DropIndex("dbo.User", "unique_AdditionalEmail");
            DropIndex("dbo.User", "unique_Email");
            DropTable("dbo.UserGroups");
            DropTable("dbo.User");
        }
    }
}
