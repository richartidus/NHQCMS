namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Ac322MultiRefAndParentsToImsDocument : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Nhqc3sGlobalRoleImsDocument",
                c => new
                    {
                        Nhqc3sGlobalRole_Id = c.Int(nullable: false),
                        ImsDocument_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Nhqc3sGlobalRole_Id, t.ImsDocument_Id })
                .ForeignKey("dbo.Nhqc3sGlobalRole", t => t.Nhqc3sGlobalRole_Id, cascadeDelete: true)
                .ForeignKey("dbo.ImsDocument", t => t.ImsDocument_Id, cascadeDelete: true)
                .Index(t => t.Nhqc3sGlobalRole_Id)
                .Index(t => t.ImsDocument_Id);
            
            CreateTable(
                "dbo.Ac322DocumentMultiRef",
                c => new
                    {
                        Ac322DocumentId = c.Int(nullable: false),
                        MultiRefId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Ac322DocumentId, t.MultiRefId })
                .ForeignKey("dbo.Ac322Document", t => t.Ac322DocumentId, cascadeDelete: true)
                .ForeignKey("dbo.Group", t => t.MultiRefId, cascadeDelete: true)
                .Index(t => t.Ac322DocumentId)
                .Index(t => t.MultiRefId);
            
            AddColumn("dbo.ImsDocument", "ParentDocument_Id", c => c.Int());
            CreateIndex("dbo.ImsDocument", "ParentDocument_Id");
            AddForeignKey("dbo.ImsDocument", "ParentDocument_Id", "dbo.ImsDocument", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImsDocument", "ParentDocument_Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Ac322DocumentMultiRef", "MultiRefId", "dbo.Group");
            DropForeignKey("dbo.Ac322DocumentMultiRef", "Ac322DocumentId", "dbo.Ac322Document");
            DropForeignKey("dbo.Nhqc3sGlobalRoleImsDocument", "ImsDocument_Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Nhqc3sGlobalRoleImsDocument", "Nhqc3sGlobalRole_Id", "dbo.Nhqc3sGlobalRole");
            DropIndex("dbo.ImsDocument", new[] { "ParentDocument_Id" });
            DropIndex("dbo.Ac322DocumentMultiRef", new[] { "MultiRefId" });
            DropIndex("dbo.Ac322DocumentMultiRef", new[] { "Ac322DocumentId" });
            DropIndex("dbo.Nhqc3sGlobalRoleImsDocument", new[] { "ImsDocument_Id" });
            DropIndex("dbo.Nhqc3sGlobalRoleImsDocument", new[] { "Nhqc3sGlobalRole_Id" });
            DropColumn("dbo.ImsDocument", "ParentDocument_Id");
            DropTable("dbo.Ac322DocumentMultiRef");
            DropTable("dbo.Nhqc3sGlobalRoleImsDocument");
        }
    }
}
