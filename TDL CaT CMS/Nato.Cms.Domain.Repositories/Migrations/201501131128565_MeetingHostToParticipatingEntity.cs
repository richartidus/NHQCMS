namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MeetingHostToParticipatingEntity : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Meeting", "HostId", "dbo.Nation");
            AddForeignKey("dbo.Meeting", "HostId", "dbo.ParticipatingEntity", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Meeting", "HostId", "dbo.ParticipatingEntity");
            AddForeignKey("dbo.Meeting", "HostId", "dbo.Nation", "Id");
        }
    }
}
