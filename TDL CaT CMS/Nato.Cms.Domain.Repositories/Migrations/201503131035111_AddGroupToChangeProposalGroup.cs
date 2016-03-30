namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroupToChangeProposalGroup : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ChangeProposalGroup", "Number", c => c.Int(nullable: false));
            AddColumn("dbo.ChangeProposalGroup", "Group_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.ChangeProposalGroup", "Group_Id");
            AddForeignKey("dbo.ChangeProposalGroup", "Group_Id", "dbo.Group", "Id", cascadeDelete: true);
            DropColumn("dbo.ChangeProposalGroup", "GroupNumber");         
        }
        
        public override void Down()
        {
            AddColumn("dbo.ChangeProposalGroup", "GroupNumber", c => c.Int(nullable: false));
            DropForeignKey("dbo.ChangeProposalGroup", "Group_Id", "dbo.Group");
            DropIndex("dbo.ChangeProposalGroup", new[] { "Group_Id" });
            DropColumn("dbo.ChangeProposalGroup", "Group_Id");
            DropColumn("dbo.ChangeProposalGroup", "Number");
        }
    }
}
