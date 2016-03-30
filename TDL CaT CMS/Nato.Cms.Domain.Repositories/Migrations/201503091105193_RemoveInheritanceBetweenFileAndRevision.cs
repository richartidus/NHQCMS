namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveInheritanceBetweenFileAndRevision : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DocumentVotingLink", "FK_dbo.DocumentVotingLink_dbo.FileRevision_RevisionId");
            DropForeignKey("dbo.References", "FK_dbo.References_dbo.FileRevision_DocumentId");
            DropForeignKey("dbo.Revision", "FK_dbo.FileRevision_dbo.FileBase_Id");
            DropForeignKey("dbo.ReportReference", "FK_dbo.ReportReference_dbo.FileRevision_DocumentId");
            DropIndex("dbo.Revision", new[] { "Id" });
            RenameColumn(table: "dbo.File", name: "CurrentFileTypeId", newName: "TypeId");
            RenameIndex(table: "dbo.File", name: "IX_CurrentFileTypeId", newName: "IX_TypeId");
            DropPrimaryKey("dbo.Revision");
            AddColumn("dbo.Revision", "AcceptedDate", c => c.DateTime());
            AddColumn("dbo.Revision", "Status", c => c.Byte(nullable: false));
            AddColumn("dbo.Revision", "FileId", c => c.Int(nullable: false));
            AddColumn("dbo.Revision", "Archived", c => c.Boolean(nullable: false));
            AlterColumn("dbo.Revision", "Id", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.Revision", "Id");
            CreateIndex("dbo.Revision", "FileId");
            AddForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.Revision", "Id", cascadeDelete: false);
            AddForeignKey("dbo.References", "DocumentId", "dbo.Revision", "Id", cascadeDelete: false);
            Sql(@"UPDATE dbo.Revision  
                    SET FileId = Id");
            AddForeignKey("dbo.Revision", "FileId", "dbo.File", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ReportReference", "DocumentId", "dbo.File", "Id", cascadeDelete: false);
            DropColumn("dbo.File", "AcceptedDate");
            DropColumn("dbo.File", "Status");
        }
        
        public override void Down()
        {
            AddColumn("dbo.File", "Status", c => c.Byte(nullable: false));
            AddColumn("dbo.File", "AcceptedDate", c => c.DateTime(nullable: false));
            DropForeignKey("dbo.Revision", "FileId", "dbo.File");
            DropForeignKey("dbo.References", "DocumentId", "dbo.Revision");
            DropForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.ReportReference", "DocumentId", "dbo.Revision");
            DropIndex("dbo.Revision", new[] { "FileId" });
            DropPrimaryKey("dbo.Revision");
            AlterColumn("dbo.Revision", "Id", c => c.Int(nullable: false));
            DropColumn("dbo.Revision", "Archived");
            DropColumn("dbo.Revision", "FileId");
            DropColumn("dbo.Revision", "Status");
            DropColumn("dbo.Revision", "AcceptedDate");
            AddPrimaryKey("dbo.Revision", "Id");
            RenameIndex(table: "dbo.File", name: "IX_TypeId", newName: "IX_CurrentFileTypeId");
            RenameColumn(table: "dbo.File", name: "TypeId", newName: "CurrentFileTypeId");
            CreateIndex("dbo.Revision", "Id");
            AddForeignKey("dbo.Revision", "Id", "dbo.File", "Id", name: "FK_dbo.FileRevision_dbo.FileBase_Id");
            AddForeignKey("dbo.References", "DocumentId", "dbo.Revision", "Id", name: "FK_dbo.References_dbo.FileRevision_DocumentId");
            AddForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.Revision", "Id",name:"FK_dbo.DocumentVotingLink_dbo.FileRevision_RevisionId");
            AddForeignKey("dbo.ReportReference", "DocumentId", "dbo.Revision", "Id", name: "FK_dbo.ReportReference_dbo.FileRevision_DocumentId");
        }
    }
}
