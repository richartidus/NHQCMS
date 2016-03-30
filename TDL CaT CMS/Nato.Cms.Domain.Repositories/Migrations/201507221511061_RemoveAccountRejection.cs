namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveAccountRejection : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AccountRejection", "Id", "dbo.Account");
            DropForeignKey("dbo.AccountRejection", "Rejector_Id", "dbo.User");
            DropIndex("dbo.AccountRejection", new[] { "Id" });
            DropIndex("dbo.AccountRejection", new[] { "Rejector_Id" });
            DropTable("dbo.AccountRejection");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.AccountRejection",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        RejectorRole = c.Int(nullable: false),
                        Reason = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Rejector_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.AccountRejection", "Rejector_Id");
            CreateIndex("dbo.AccountRejection", "Id");
            AddForeignKey("dbo.AccountRejection", "Rejector_Id", "dbo.User", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AccountRejection", "Id", "dbo.Account", "Id");
        }
    }
}
