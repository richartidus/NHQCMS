namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CorrectedConfigTargetEditionConstraints : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition");
            DropIndex("dbo.ChangeProposal", new[] { "TargetEdition_Id" });
            AddColumn("dbo.ChangeProposal", "ConfigurationItem_Id", c => c.Int(nullable: false));
            AlterColumn("dbo.ChangeProposal", "TargetEdition_Id", c => c.Int());
            CreateIndex("dbo.ChangeProposal", "ConfigurationItem_Id");
            CreateIndex("dbo.ChangeProposal", "TargetEdition_Id");
            AddForeignKey("dbo.ChangeProposal", "ConfigurationItem_Id", "dbo.ConfigurationItem", "Id", cascadeDelete: true);
            AddForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition");
            DropForeignKey("dbo.ChangeProposal", "ConfigurationItem_Id", "dbo.ConfigurationItem");
            DropIndex("dbo.ChangeProposal", new[] { "TargetEdition_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "ConfigurationItem_Id" });
            AlterColumn("dbo.ChangeProposal", "TargetEdition_Id", c => c.Int(nullable: false));
            DropColumn("dbo.ChangeProposal", "ConfigurationItem_Id");
            CreateIndex("dbo.ChangeProposal", "TargetEdition_Id");
            AddForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition", "Id", cascadeDelete: true);
        }
    }
}
