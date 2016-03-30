namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddEditionIncorporatedPropertyToCP : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ChangeProposal", "EditionIncorporatedIn_Id", c => c.Int());
            CreateIndex("dbo.ChangeProposal", "EditionIncorporatedIn_Id");
            AddForeignKey("dbo.ChangeProposal", "EditionIncorporatedIn_Id", "dbo.ConfigurationItemEdition", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ChangeProposal", "EditionIncorporatedIn_Id", "dbo.ConfigurationItemEdition");
            DropIndex("dbo.ChangeProposal", new[] { "EditionIncorporatedIn_Id" });
            DropColumn("dbo.ChangeProposal", "EditionIncorporatedIn_Id");
        }
    }
}
