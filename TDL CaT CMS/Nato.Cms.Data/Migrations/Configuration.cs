namespace Nato.Cms.Data.Migrations
{
    using Nato.Cms.Data.Migrations.Operation;
    using Nato.Cms.Models.Domain;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Nato.Cms.Data.CmsDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Nato.Cms.Data.CmsDbContext";
            SetSqlGenerator("System.Data.SqlClient", new IdentityChangeMigrationSqlGenerator());
        }

        protected override void Seed(Nato.Cms.Data.CmsDbContext context)
        {

            /*

            var communities =  context.Set<Community>();

            var natoCommunity = new Community("NATO");
            var eapcCommunity = new Community("EAPC");

            communities.AddOrUpdate<Community>(natoCommunity);
            communities.AddOrUpdate<Community>(eapcCommunity);

            context.SaveChanges();

            //save communities

            var nations = new List<Nation>()
            {
                new Nation("Czech Republic")    {ShortAbbreviation="CZ", Abbreviation="CZE",Community=natoCommunity},	
                new Nation("Denmark")	        {ShortAbbreviation="DA", Abbreviation="DNK",Community=natoCommunity},		
                new Nation("Estonia")	        {ShortAbbreviation="ES", Abbreviation="EST",Community=natoCommunity},		
                new Nation("France")	        {ShortAbbreviation="FR", Abbreviation="FRA",Community=natoCommunity},	
                new Nation("Germany")	        {ShortAbbreviation="GE", Abbreviation="DEU",Community=natoCommunity},	
                new Nation("Greece")	        {ShortAbbreviation="GR", Abbreviation="GRC",Community=natoCommunity},	
                new Nation("Hungary")	        {ShortAbbreviation="HU", Abbreviation="HUN",Community=natoCommunity},	
                new Nation("Italy")	            {ShortAbbreviation="IT", Abbreviation="ITA",Community=natoCommunity},	
                new Nation("Lithuania")	        {ShortAbbreviation="LI", Abbreviation="LTU",Community=natoCommunity},		
                new Nation("Netherlands")	    {ShortAbbreviation="NL", Abbreviation="NLD",Community=natoCommunity},		
                new Nation("Norway")	        {ShortAbbreviation="NO", Abbreviation="NOR",Community=natoCommunity},		
                new Nation("Poland")	        {ShortAbbreviation="PL", Abbreviation="POL",Community=natoCommunity},		
                new Nation("Portugal")	        {ShortAbbreviation="PO", Abbreviation="PRT",Community=natoCommunity},		
                new Nation("Romania")	        {ShortAbbreviation="RO", Abbreviation="ROU",Community=natoCommunity},		
                new Nation("Slovakia")	        {ShortAbbreviation="SK", Abbreviation="SVK",Community=natoCommunity},		
                new Nation("Slovenia")	        {ShortAbbreviation="SN", Abbreviation="SVN",Community=natoCommunity},		
                new Nation("Spain")	            {ShortAbbreviation="SP", Abbreviation="ESP",Community=natoCommunity},	     
                new Nation("Turkey")	        {ShortAbbreviation="TU", Abbreviation="TUR",Community=natoCommunity},		
                new Nation("United Kingdom")	{ShortAbbreviation="UK", Abbreviation="GBR",Community=natoCommunity},	
                new Nation("United States")	    {ShortAbbreviation="US", Abbreviation="USA",Community=natoCommunity},	
                new Nation("Belgium")	        {ShortAbbreviation="BE", Abbreviation="BEL",Community=natoCommunity},	
                new Nation("Bulgaria")	        {ShortAbbreviation="BU", Abbreviation="BGR",Community=natoCommunity},		
                new Nation("Canada")	        {ShortAbbreviation="CA", Abbreviation="CAN",Community=natoCommunity},		       
                new Nation("Croatia")	        {ShortAbbreviation="HR", Abbreviation="HRV",Community=natoCommunity},		
                new Nation("Albania")	        {ShortAbbreviation="AL", Abbreviation="ALB",Community=natoCommunity},	
                new Nation("Iceland")	        {ShortAbbreviation="IS", Abbreviation="ISL",Community=natoCommunity},		
                new Nation("Luxembourg")	    {ShortAbbreviation="LU", Abbreviation="LUX",Community=natoCommunity},		
                new Nation("Latvia")	        {ShortAbbreviation="LA", Abbreviation="LVA",Community=natoCommunity}		
            };

            var nationsContext = context.Set<Nation>();

            nationsContext.AddOrUpdate(nations.ToArray());

            context.SaveChanges();

            var unclassified = new Classification("Unclassified", true);
            var secret = new Classification("Secret", false);

            */


            
            //  This method will be called after migrating to the latest version.
            //  You can use the DbSet<T>.AddOrUpdate() helper extension method 
            //  to avoid creating duplicate seed data. E.g.
            //
            //    context.People.AddOrUpdate(
            //      p => p.FullName,
            //      new Person { FullName = "Andrew Peters" },
            //      new Person { FullName = "Brice Lambson" },
            //      new Person { FullName = "Rowan Miller" }
            //    );
            //
        }
    }
}
