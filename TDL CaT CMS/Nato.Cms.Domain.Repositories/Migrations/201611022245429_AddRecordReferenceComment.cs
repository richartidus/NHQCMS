namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRecordReferenceComment : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.RecordReferenceComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordReference_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordReference", t => t.RecordReference_Id)
                .Index(t => t.RecordReference_Id);
            
            DropColumn("dbo.RecordReference", "Comments");
        }
        
        public override void Down()
        {
            AddColumn("dbo.RecordReference", "Comments", c => c.String());
            DropForeignKey("dbo.RecordReferenceComment", "RecordReference_Id", "dbo.RecordReference");
            DropIndex("dbo.RecordReferenceComment", new[] { "RecordReference_Id" });
            DropTable("dbo.RecordReferenceComment");
        }
    }
}
