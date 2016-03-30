namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CiCustodianToParticipatingEntity : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.Nation");
            AddForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.ParticipatingEntity", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.ParticipatingEntity");
            AddForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.Nation", "Id");
        }
    }
}
