namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCmsWideRole : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CmsWideRole",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Role = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => new { t.Role, t.UserId }, unique: true, name: "ix_cmswiderole_user_role_unique");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CmsWideRole", "UserId", "dbo.User");
            DropIndex("dbo.CmsWideRole", "ix_cmswiderole_user_role_unique");
            DropTable("dbo.CmsWideRole");
        }
    }
}
