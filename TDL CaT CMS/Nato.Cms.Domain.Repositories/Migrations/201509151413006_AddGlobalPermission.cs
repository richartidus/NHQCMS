namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGlobalPermission : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.GlobalPermission",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Role = c.Int(nullable: false),
                        Permission = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => new { t.Role, t.Permission }, unique: true, name: "ix_role_permission_unique");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.GlobalPermission", "ix_role_permission_unique");
            DropTable("dbo.GlobalPermission");
        }
    }
}
