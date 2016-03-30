namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSupportStaff : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.SupportStaff",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ParticipatingEntity", t => t.Id)
                .Index(t => t.Id);
            
            AddColumn("dbo.Group", "SupportStaff_Id", c => c.Int());
            CreateIndex("dbo.Group", "SupportStaff_Id");
            AddForeignKey("dbo.Group", "SupportStaff_Id", "dbo.SupportStaff", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SupportStaff", "Id", "dbo.ParticipatingEntity");
            DropForeignKey("dbo.Group", "SupportStaff_Id", "dbo.SupportStaff");
            DropIndex("dbo.SupportStaff", new[] { "Id" });
            DropIndex("dbo.Group", new[] { "SupportStaff_Id" });
            DropColumn("dbo.Group", "SupportStaff_Id");
            DropTable("dbo.SupportStaff");
        }
    }
}
