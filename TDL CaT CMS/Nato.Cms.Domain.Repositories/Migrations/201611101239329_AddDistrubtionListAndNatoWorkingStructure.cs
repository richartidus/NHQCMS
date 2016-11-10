namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDistrubtionListAndNatoWorkingStructure : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Platform", "OwnerId", "dbo.DocumentOwner");
            DropForeignKey("dbo.User", "AssociatedBody_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Meeting", "HostId", "dbo.DocumentOwner");
            DropForeignKey("dbo.Nation", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.NatoBody", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.SupportStaff", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency");
            DropIndex("dbo.DocumentOwner", "unique_name");
            DropIndex("dbo.NatoAgency", "unique_Name");
            DropPrimaryKey("dbo.DocumentOwner");
            DropPrimaryKey("dbo.NatoAgency");
            CreateTable(
                "dbo.NatoWorkingStructure",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            AlterColumn("dbo.DocumentOwner", "Id", c => c.Int(nullable: false));
            AlterColumn("dbo.NatoAgency", "Id", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.DocumentOwner", "Id");
            AddPrimaryKey("dbo.NatoAgency", "Id");
            CreateIndex("dbo.NatoAgency", "Id");
            CreateIndex("dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.NatoAgency", "Id", "dbo.NatoWorkingStructure", "Id");
            AddForeignKey("dbo.DocumentOwner", "Id", "dbo.NatoWorkingStructure", "Id");
            AddForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Platform", "OwnerId", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "DocumentOwner_Id", "dbo.DocumentOwner", "Id", cascadeDelete: true);
            AddForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "DocumentOwner_Id", "dbo.DocumentOwner", "Id", cascadeDelete: true);
            AddForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Meeting", "HostId", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.User", "AssociatedBody_Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Nation", "Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.NatoBody", "Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.SupportStaff", "Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.OfficeSymbolNatoAgencies", "NatoAgency_Id", "dbo.NatoAgency", "Id", cascadeDelete: true);
            AddForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency", "Id");
            DropColumn("dbo.DocumentOwner", "Name");
            DropColumn("dbo.DocumentOwner", "Archived");
            DropColumn("dbo.NatoAgency", "Name");
            DropColumn("dbo.NatoAgency", "Archived");
        }
        
        public override void Down()
        {
            AddColumn("dbo.NatoAgency", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.NatoAgency", "Name", c => c.String(nullable: false, maxLength: 60));
            AddColumn("dbo.DocumentOwner", "Archived", c => c.Boolean(nullable: false));
            AddColumn("dbo.DocumentOwner", "Name", c => c.String(nullable: false, maxLength: 60));
            DropForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.SupportStaff", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.NatoBody", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Nation", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.User", "AssociatedBody_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Meeting", "HostId", "dbo.DocumentOwner");
            DropForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Platform", "OwnerId", "dbo.DocumentOwner");
            DropForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.DocumentOwner", "Id", "dbo.NatoWorkingStructure");
            DropForeignKey("dbo.NatoAgency", "Id", "dbo.NatoWorkingStructure");
            DropIndex("dbo.DocumentOwner", new[] { "Id" });
            DropIndex("dbo.NatoAgency", new[] { "Id" });
            DropIndex("dbo.NatoWorkingStructure", "unique_Name");
            DropPrimaryKey("dbo.NatoAgency");
            DropPrimaryKey("dbo.DocumentOwner");
            AlterColumn("dbo.NatoAgency", "Id", c => c.Int(nullable: false, identity: true));
            AlterColumn("dbo.DocumentOwner", "Id", c => c.Int(nullable: false, identity: true));
            DropTable("dbo.NatoWorkingStructure");
            AddPrimaryKey("dbo.NatoAgency", "Id");
            AddPrimaryKey("dbo.DocumentOwner", "Id");
            CreateIndex("dbo.NatoAgency", "Name", unique: true, name: "unique_Name");
            CreateIndex("dbo.DocumentOwner", "Name", unique: true, name: "unique_name");
            AddForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency", "Id");
            AddForeignKey("dbo.OfficeSymbolNatoAgencies", "NatoAgency_Id", "dbo.NatoAgency", "Id", cascadeDelete: true);
            AddForeignKey("dbo.SupportStaff", "Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.NatoBody", "Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Nation", "Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Meeting", "HostId", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "DocumentOwner_Id", "dbo.DocumentOwner", "Id", cascadeDelete: true);
            AddForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "DocumentOwner_Id", "dbo.DocumentOwner", "Id", cascadeDelete: true);
            AddForeignKey("dbo.User", "AssociatedBody_Id", "dbo.DocumentOwner", "Id");
            AddForeignKey("dbo.Platform", "OwnerId", "dbo.DocumentOwner", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.DocumentOwner", "Id", cascadeDelete: true);
        }
    }
}
