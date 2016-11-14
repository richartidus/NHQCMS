namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddAc322DocumentReference : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ac322DocumentReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Ac322DocumentId = c.Int(nullable: false),
                        ReferencedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AC322", t => t.Ac322DocumentId)
                .ForeignKey("dbo.Revision", t => t.ReferencedRevisionId, cascadeDelete: true)
                .Index(t => new { t.Ac322DocumentId, t.Position }, unique: true, name: "ix_Ac322DocumentReference_Ac322Document_Position_unique")
                .Index(t => new { t.Ac322DocumentId, t.ReferencedRevisionId }, unique: true, name: "ix_Ac322DocumentReference_Ac322Document_ReferencedRevision_unique");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ac322DocumentReference", "ReferencedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Ac322DocumentReference", "Ac322DocumentId", "dbo.AC322");
            DropIndex("dbo.Ac322DocumentReference", "ix_Ac322DocumentReference_Ac322Document_ReferencedRevision_unique");
            DropIndex("dbo.Ac322DocumentReference", "ix_Ac322DocumentReference_Ac322Document_Position_unique");
            DropTable("dbo.Ac322DocumentReference");
        }
    }
}
