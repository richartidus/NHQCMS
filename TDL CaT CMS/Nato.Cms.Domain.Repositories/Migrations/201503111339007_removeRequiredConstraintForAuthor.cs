using Nato.Cms.Domain.Repositories.Migrations.Operation;

namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class removeRequiredConstraintForAuthor : DbMigration
    {
        public override void Up()
        {
            this.ChangeIdentity(IdentityChange.SwitchIdentityOn, "dbo.Revision", "Id")
                .WithDependentColumn("dbo.References", "DocumentId")
                .WithDependentColumn("dbo.DocumentVotingLink","RevisionId");
            DropForeignKey("dbo.File", "Author_Id", "dbo.User");
            DropIndex("dbo.File", new[] { "Author_Id" });
            AlterColumn("dbo.File", "Author_Id", c => c.Int());
            CreateIndex("dbo.File", "Author_Id");
            AddForeignKey("dbo.File", "Author_Id", "dbo.User", "Id");
            
        }
        
        public override void Down()
        {
            this.ChangeIdentity(IdentityChange.SwitchIdentityOff, "dbo.Revision", "Id")
                .WithDependentColumn("dbo.References", "DocumentId")
                .WithDependentColumn("dbo.DocumentVotingLink", "RevisionId");
            DropForeignKey("dbo.File", "Author_Id", "dbo.User");
            DropIndex("dbo.File", new[] { "Author_Id" });
            AlterColumn("dbo.File", "Author_Id", c => c.Int(nullable: false));
            CreateIndex("dbo.File", "Author_Id");
            AddForeignKey("dbo.File", "Author_Id", "dbo.User", "Id", cascadeDelete: false);
        }
    }
}
