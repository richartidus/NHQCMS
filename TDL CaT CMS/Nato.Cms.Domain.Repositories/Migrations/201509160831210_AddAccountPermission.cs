namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAccountPermission : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AccountPermission",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountId = c.Int(nullable: false),
                        Permission = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Account", t => t.AccountId, cascadeDelete: true)
                .Index(t => new { t.AccountId, t.Permission }, unique: true, name: "ix_account_permission_unique");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AccountPermission", "AccountId", "dbo.Account");
            DropIndex("dbo.AccountPermission", "ix_account_permission_unique");
            DropTable("dbo.AccountPermission");
        }
    }
}
