namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAccountRejection : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AccountRejection",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Rejector_Id = c.Int(nullable: false),
                        RejectorRole = c.Int(nullable: false),
                        Reason = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Account", t => t.Id)
                .ForeignKey("dbo.User", t => t.Rejector_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.Rejector_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AccountRejection", "Rejector_Id", "dbo.User");
            DropForeignKey("dbo.AccountRejection", "Id", "dbo.Account");
            DropIndex("dbo.AccountRejection", new[] { "Rejector_Id" });
            DropIndex("dbo.AccountRejection", new[] { "Id" });
            DropTable("dbo.AccountRejection");
        }
    }
}
