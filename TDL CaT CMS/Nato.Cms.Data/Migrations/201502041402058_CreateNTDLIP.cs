namespace Nato.Cms.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateNTDLIP : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Category",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.DataLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        CategoryId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Category", t => t.CategoryId)
                .Index(t => t.CategoryId);
            
            CreateTable(
                "dbo.Platform",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        RetirementDate = c.DateTime(),
                        ReviewDate = c.DateTime(nullable: false),
                        SourceReleaseDate = c.DateTime(nullable: false),
                        ServiceId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        VersionId = c.Int(),
                        LastModifiedBy = c.Int(nullable: false),
                        PlatformRoleId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ParticipatingEntity", t => t.NationId, cascadeDelete: true)
                .ForeignKey("dbo.PlatformRole", t => t.PlatformRoleId)
                .ForeignKey("dbo.Service", t => t.ServiceId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.LastModifiedBy, cascadeDelete: true)
                .ForeignKey("dbo.PlatformVersion", t => t.VersionId)
                .Index(t => t.ServiceId)
                .Index(t => t.NationId)
                .Index(t => t.VersionId)
                .Index(t => t.LastModifiedBy)
                .Index(t => t.PlatformRoleId);
            
            CreateTable(
                "dbo.PlatformRole",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Service",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PlatformVersion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Comment = c.String(),
                        StartDate = c.DateTime(),
                        EndDate = c.DateTime(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PlatformDataLinkPriority",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        PlatformId = c.Int(nullable: false),
                        DataLinkId = c.Int(nullable: false),
                        PriorityId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DataLink", t => t.DataLinkId, cascadeDelete: true)
                .ForeignKey("dbo.Platform", t => t.PlatformId, cascadeDelete: true)
                .ForeignKey("dbo.Priority", t => t.PriorityId, cascadeDelete: true)
                .Index(t => t.PlatformId)
                .Index(t => t.DataLinkId)
                .Index(t => t.PriorityId);
            
            CreateTable(
                "dbo.Priority",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PlatformDataLinkPriority", "PriorityId", "dbo.Priority");
            DropForeignKey("dbo.PlatformDataLinkPriority", "PlatformId", "dbo.Platform");
            DropForeignKey("dbo.PlatformDataLinkPriority", "DataLinkId", "dbo.DataLink");
            DropForeignKey("dbo.Platform", "VersionId", "dbo.PlatformVersion");
            DropForeignKey("dbo.Platform", "LastModifiedBy", "dbo.User");
            DropForeignKey("dbo.Platform", "ServiceId", "dbo.Service");
            DropForeignKey("dbo.Platform", "PlatformRoleId", "dbo.PlatformRole");
            DropForeignKey("dbo.Platform", "NationId", "dbo.ParticipatingEntity");
            DropForeignKey("dbo.DataLink", "CategoryId", "dbo.Category");
            DropIndex("dbo.PlatformDataLinkPriority", new[] { "PriorityId" });
            DropIndex("dbo.PlatformDataLinkPriority", new[] { "DataLinkId" });
            DropIndex("dbo.PlatformDataLinkPriority", new[] { "PlatformId" });
            DropIndex("dbo.Platform", new[] { "PlatformRoleId" });
            DropIndex("dbo.Platform", new[] { "LastModifiedBy" });
            DropIndex("dbo.Platform", new[] { "VersionId" });
            DropIndex("dbo.Platform", new[] { "NationId" });
            DropIndex("dbo.Platform", new[] { "ServiceId" });
            DropIndex("dbo.DataLink", new[] { "CategoryId" });
            DropTable("dbo.Priority");
            DropTable("dbo.PlatformDataLinkPriority");
            DropTable("dbo.PlatformVersion");
            DropTable("dbo.Service");
            DropTable("dbo.PlatformRole");
            DropTable("dbo.Platform");
            DropTable("dbo.DataLink");
            DropTable("dbo.Category");
        }
    }
}
