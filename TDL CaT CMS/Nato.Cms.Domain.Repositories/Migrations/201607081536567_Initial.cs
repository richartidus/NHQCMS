namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentOwner",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Abbreviation = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 60),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Abbreviation, unique: true, name: "unique_Abbreviation")
                .Index(t => t.Name, unique: true, name: "unique_name");
            
            CreateTable(
                "dbo.Community",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                        Abbreviation = c.String(nullable: false, maxLength: 8),
                        IsNatoCommunity = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name")
                .Index(t => t.Abbreviation, unique: true, name: "unique_Abbreviation");
            
            CreateTable(
                "dbo.Releasability",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                        OriginatorsChoice = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.Classification",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                        InternetTransmissible = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.Group",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200),
                        ParentId = c.Int(),
                        GroupType = c.Byte(nullable: false),
                        FullName = c.String(maxLength: 200),
                        DocumentPrefix = c.String(),
                        GroupLogoLocation = c.String(),
                        Archived = c.Boolean(nullable: false),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                        SupportStaff_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.ParentId)
                .ForeignKey("dbo.SupportStaff", t => t.SupportStaff_Id)
                .Index(t => t.Name, unique: true, name: "unique_name")
                .Index(t => t.ParentId)
                .Index(t => t.SupportStaff_Id);
            
            CreateTable(
                "dbo.Account",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        GroupId = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        Role = c.Int(nullable: false),
                        Approved = c.Boolean(nullable: false),
                        RequestReason = c.String(),
                        RecieveEmailNotifications = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.GroupId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => new { t.UserId, t.GroupId }, unique: true, name: "ix_account_user_group_unique");
            
            CreateTable(
                "dbo.AccountPermission",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountId = c.Int(nullable: false),
                        Permission = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Account", t => t.AccountId, cascadeDelete: true)
                .Index(t => new { t.AccountId, t.Permission }, unique: true, name: "ix_account_permission_unique");
            
            CreateTable(
                "dbo.User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AspNetMembershipId = c.Guid(),
                        LastName = c.String(nullable: false, maxLength: 50),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        Status = c.Int(nullable: false),
                        SubStatus = c.Int(),
                        Organisation = c.String(nullable: false, maxLength: 50),
                        Position = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 255),
                        AdditionalEmail = c.String(maxLength: 255),
                        Phone = c.String(nullable: false, maxLength: 20),
                        NsnDsn = c.String(maxLength: 20),
                        Fax = c.String(maxLength: 20),
                        AddressLine1 = c.String(maxLength: 200),
                        AddressLine2 = c.String(maxLength: 200),
                        AddressLine3 = c.String(maxLength: 200),
                        City = c.String(nullable: false, maxLength: 200),
                        State = c.String(maxLength: 200),
                        ZipCode = c.String(nullable: false, maxLength: 200),
                        SuperUser = c.Boolean(nullable: false),
                        CreationToken = c.String(),
                        Archived = c.Boolean(nullable: false),
                        AssociatedBody_Id = c.Int(),
                        Country_Id = c.Int(),
                        MilitaryService_Id = c.Int(),
                        Nationality_Id = c.Int(),
                        OfficeSymbol_Id = c.Int(),
                        NatoAgency_Id = c.Int(),
                        NatoGrade_Id = c.Int(),
                        NatoRankTitle_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.AssociatedBody_Id)
                .ForeignKey("dbo.Nation", t => t.Country_Id)
                .ForeignKey("dbo.MilitaryService", t => t.MilitaryService_Id)
                .ForeignKey("dbo.Nation", t => t.Nationality_Id)
                .ForeignKey("dbo.OfficeSymbol", t => t.OfficeSymbol_Id)
                .ForeignKey("dbo.NatoAgency", t => t.NatoAgency_Id)
                .ForeignKey("dbo.NatoRankTitle", t => t.NatoGrade_Id)
                .ForeignKey("dbo.NatoRankTitle", t => t.NatoRankTitle_Id)
                .Index(t => t.Email, unique: true, name: "unique_Email")
                .Index(t => t.AssociatedBody_Id)
                .Index(t => t.Country_Id)
                .Index(t => t.MilitaryService_Id)
                .Index(t => t.Nationality_Id)
                .Index(t => t.OfficeSymbol_Id)
                .Index(t => t.NatoAgency_Id)
                .Index(t => t.NatoGrade_Id)
                .Index(t => t.NatoRankTitle_Id);
            
            CreateTable(
                "dbo.MilitaryService",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 20),
                        Abbreviation = c.String(nullable: false, maxLength: 2),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name")
                .Index(t => t.Abbreviation, unique: true, name: "unique_Abbreviation");
            
            CreateTable(
                "dbo.NatoAgency",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SeniorNatoBodyId = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 60),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NatoBody", t => t.SeniorNatoBodyId)
                .Index(t => t.SeniorNatoBodyId)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.OfficeSymbol",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 25),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.NatoRankTitle",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 12),
                        RankOrTitle = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.Notification",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Time = c.DateTime(nullable: false),
                        Category = c.Int(nullable: false),
                        Message = c.String(nullable: false),
                        Controller = c.String(),
                        Action = c.String(),
                        Read = c.Boolean(nullable: false),
                        ActionId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                        User_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id, cascadeDelete: true)
                .Index(t => t.User_Id);
            
            CreateTable(
                "dbo.Meeting",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Status = c.Int(nullable: false),
                        Start = c.DateTime(nullable: false, storeType: "date"),
                        End = c.DateTime(nullable: false, storeType: "date"),
                        Number = c.Int(nullable: false),
                        Location = c.String(),
                        HostId = c.Int(),
                        GroupId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.GroupId, cascadeDelete: true)
                .ForeignKey("dbo.DocumentOwner", t => t.HostId)
                .Index(t => t.HostId)
                .Index(t => t.GroupId);
            
            CreateTable(
                "dbo.ConfigurationItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Abbreviation = c.String(nullable: false, maxLength: 10),
                        CustodianId = c.Int(nullable: false),
                        GroupId = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Dormant = c.Boolean(nullable: false),
                        CiOrder = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.CustodianId, cascadeDelete: true)
                .ForeignKey("dbo.Group", t => t.GroupId, cascadeDelete: true)
                .Index(t => t.CustodianId)
                .Index(t => t.GroupId);
            
            CreateTable(
                "dbo.ConfigurationItemEdition",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        ConfigurationItemId = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false),
                        CurrentBaseline = c.Boolean(nullable: false),
                        StatusOrder = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ConfigurationItem", t => t.ConfigurationItemId, cascadeDelete: true)
                .Index(t => t.ConfigurationItemId);
            
            CreateTable(
                "dbo.DocumentNumberComponentOrdering",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.String(nullable: false, maxLength: 250),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Order, unique: true, name: "unique_Order");
            
            CreateTable(
                "dbo.Document",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false),
                        DocumentNumberBase = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Originator_Id = c.Int(),
                        Type_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.Originator_Id)
                .ForeignKey("dbo.DocumentType", t => t.Type_Id, cascadeDelete: true)
                .Index(t => t.Originator_Id)
                .Index(t => t.Type_Id);
            
            CreateTable(
                "dbo.Revision",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ApprovedDate = c.DateTime(),
                        RevisionNumber = c.Int(nullable: false),
                        Status = c.Byte(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Classification_Id = c.Int(nullable: false),
                        DraftFile_Id = c.Int(),
                        PublishedFile_Id = c.Int(),
                        PublishedOriginalFile_Id = c.Int(),
                        Meeting_Id = c.Int(),
                        Releasability_Id = c.Int(nullable: false),
                        Document_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classification", t => t.Classification_Id, cascadeDelete: true)
                .ForeignKey("dbo.File", t => t.DraftFile_Id)
                .ForeignKey("dbo.File", t => t.PublishedFile_Id)
                .ForeignKey("dbo.File", t => t.PublishedOriginalFile_Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id)
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .ForeignKey("dbo.Document", t => t.Document_Id, cascadeDelete: true)
                .Index(t => t.Classification_Id)
                .Index(t => t.DraftFile_Id)
                .Index(t => t.PublishedFile_Id)
                .Index(t => t.PublishedOriginalFile_Id)
                .Index(t => t.Meeting_Id)
                .Index(t => t.Releasability_Id)
                .Index(t => t.Document_Id);
            
            CreateTable(
                "dbo.DocumentCollaborations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TargetEndDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(),
                        Archived = c.Boolean(nullable: false),
                        OriginatorUser_Id = c.Int(),
                        Revision_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.OriginatorUser_Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id, cascadeDelete: true)
                .Index(t => t.OriginatorUser_Id)
                .Index(t => t.Revision_Id);
            
            CreateTable(
                "dbo.CollaborationMessage",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Message = c.String(nullable: false, maxLength: 254),
                        TimeSubmitted = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Author_Id = c.Int(nullable: false),
                        Collaboration_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.Author_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentCollaborations", t => t.Collaboration_Id, cascadeDelete: true)
                .Index(t => t.Author_Id)
                .Index(t => t.Collaboration_Id);
            
            CreateTable(
                "dbo.Collaborators",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CollaborationRight = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        User_Id = c.Int(),
                        DocumentCollaboration_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id)
                .ForeignKey("dbo.DocumentCollaborations", t => t.DocumentCollaboration_Id)
                .Index(t => t.User_Id)
                .Index(t => t.DocumentCollaboration_Id);
            
            CreateTable(
                "dbo.File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        UploadedDate = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Author_Id = c.Int(),
                        Type_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.Author_Id)
                .ForeignKey("dbo.FileType", t => t.Type_Id, cascadeDelete: true)
                .Index(t => t.Author_Id)
                .Index(t => t.Type_Id);
            
            CreateTable(
                "dbo.FileType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Extension = c.String(nullable: false),
                        Description = c.String(nullable: false),
                        ContentType = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.DocumentType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        IsDeprecated = c.Boolean(nullable: false),
                        CanCreate = c.Boolean(nullable: false),
                        GroupTypeSubmissibleTo = c.Byte(),
                        Archived = c.Boolean(nullable: false),
                        PaperTypeAbbreviaton = c.String(),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ChangeProposalGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Number = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                        Group_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.Group_Id, cascadeDelete: true)
                .Index(t => t.Group_Id);
            
            CreateTable(
                "dbo.Movement",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MovedTime = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        ChangeProposal_Id = c.Int(),
                        Meeting_Id = c.Int(),
                        Section_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.ChangeProposal_Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id)
                .ForeignKey("dbo.Section", t => t.Section_Id)
                .Index(t => t.ChangeProposal_Id)
                .Index(t => t.Meeting_Id)
                .Index(t => t.Section_Id);
            
            CreateTable(
                "dbo.Section",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 1),
                        Active = c.Boolean(nullable: false),
                        AllowVote = c.Boolean(nullable: false),
                        MovementOrder = c.Int(nullable: false),
                        AllowRevisions = c.Boolean(nullable: false),
                        VoteFrom = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name")
                .Index(t => t.MovementOrder, unique: true, name: "unique_order");
            
            CreateTable(
                "dbo.Branch",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.VotingPeriod",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PeriodStart = c.DateTime(nullable: false),
                        PeriodEnd = c.DateTime(nullable: false),
                        VotingAssociationDate = c.DateTime(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.DocumentVotingLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RevisionId = c.Int(nullable: false),
                        VotingPeriodId = c.Int(nullable: false),
                        VotingStarted = c.DateTime(nullable: false),
                        VotingEnded = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Revision", t => t.RevisionId, cascadeDelete: true)
                .Index(t => t.RevisionId);
            
            CreateTable(
                "dbo.VotingHistory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DocumentVotingId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        SectionId = c.Int(nullable: false),
                        VoteDate = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentVotingLink", t => t.DocumentVotingId, cascadeDelete: true)
                .ForeignKey("dbo.Section", t => t.SectionId, cascadeDelete: true)
                .Index(t => t.DocumentVotingId)
                .Index(t => t.SectionId);
            
            CreateTable(
                "dbo.LogEntry",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Time = c.DateTimeOffset(nullable: false, precision: 7),
                        Level = c.String(nullable: false),
                        Logger = c.String(nullable: false),
                        Message = c.String(nullable: false),
                        ErrorReference = c.String(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SectionHeaderId = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SectionHeader", t => t.SectionHeaderId, cascadeDelete: true)
                .Index(t => t.SectionHeaderId);
            
            CreateTable(
                "dbo.Action",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Description = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        Agenda_Item_Id = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.Agenda_Item_Id, cascadeDelete: true)
                .ForeignKey("dbo.Meeting", t => t.IntroducedAtMeeting_Id)
                .Index(t => t.Agenda_Item_Id)
                .Index(t => t.IntroducedAtMeeting_Id);
            
            CreateTable(
                "dbo.References",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AgendaItemId = c.Int(nullable: false),
                        RevisionId = c.Int(nullable: false),
                        Position = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaItemId, cascadeDelete: true)
                .ForeignKey("dbo.Meeting", t => t.IntroducedAtMeeting_Id)
                .ForeignKey("dbo.Revision", t => t.RevisionId, cascadeDelete: true)
                .Index(t => t.AgendaItemId)
                .Index(t => t.RevisionId)
                .Index(t => t.IntroducedAtMeeting_Id);
            
            CreateTable(
                "dbo.SectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MeetingId = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.ReportSectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsDeleted = c.Boolean(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        FreeText = c.String(),
                        AddToNextAgenda = c.Boolean(nullable: false),
                        ReportId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Report", t => t.ReportId, cascadeDelete: true)
                .Index(t => t.ReportId);
            
            CreateTable(
                "dbo.Report",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.ReportAgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsDeleted = c.Boolean(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Position = c.Int(nullable: false),
                        FreeText = c.String(),
                        AddToNextAgenda = c.Boolean(nullable: false),
                        ReportSectionHeaderId = c.Int(nullable: false),
                        AgendaItemId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaItemId)
                .ForeignKey("dbo.ReportSectionHeader", t => t.ReportSectionHeaderId, cascadeDelete: true)
                .Index(t => t.ReportSectionHeaderId)
                .Index(t => t.AgendaItemId);
            
            CreateTable(
                "dbo.ReportAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 256),
                        IsDeleted = c.Boolean(nullable: false),
                        FreeText = c.String(),
                        Status = c.String(),
                        AddToNextAgenda = c.Boolean(nullable: false),
                        ReportAgendaItemId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.IntroducedAtMeeting_Id)
                .ForeignKey("dbo.ReportAgendaItem", t => t.ReportAgendaItemId, cascadeDelete: true)
                .Index(t => t.ReportAgendaItemId)
                .Index(t => t.IntroducedAtMeeting_Id);
            
            CreateTable(
                "dbo.ReportReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        FreeText = c.String(),
                        ReportAgendaItemId = c.Int(nullable: false),
                        RevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.IntroducedAtMeeting_Id)
                .ForeignKey("dbo.ReportAgendaItem", t => t.ReportAgendaItemId, cascadeDelete: true)
                .ForeignKey("dbo.Revision", t => t.RevisionId, cascadeDelete: true)
                .Index(t => t.ReportAgendaItemId)
                .Index(t => t.RevisionId)
                .Index(t => t.IntroducedAtMeeting_Id);
            
            CreateTable(
                "dbo.DataLinkCategories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.DataLink",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        CategoryId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DataLinkCategories", t => t.CategoryId)
                .Index(t => t.CategoryId);
            
            CreateTable(
                "dbo.Platform",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        RetirementDate = c.DateTime(),
                        ReviewDate = c.DateTime(),
                        SourceReleaseDate = c.DateTime(nullable: false),
                        Version = c.String(),
                        Comment = c.String(),
                        StartDate = c.DateTime(),
                        EndDate = c.DateTime(),
                        ServiceId = c.Int(nullable: false),
                        OwnerId = c.Int(nullable: false),
                        PlatformRoleId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.OwnerId, cascadeDelete: true)
                .ForeignKey("dbo.PlatformRole", t => t.PlatformRoleId)
                .ForeignKey("dbo.Service", t => t.ServiceId, cascadeDelete: true)
                .Index(t => t.ServiceId)
                .Index(t => t.OwnerId)
                .Index(t => t.PlatformRoleId);
            
            CreateTable(
                "dbo.DataLinkImplementationDetail",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        PlatformId = c.Int(nullable: false),
                        DataLinkId = c.Int(nullable: false),
                        PriorityId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DataLink", t => t.DataLinkId, cascadeDelete: true)
                .ForeignKey("dbo.DataLinkImplementationPriority", t => t.PriorityId, cascadeDelete: true)
                .ForeignKey("dbo.Platform", t => t.PlatformId, cascadeDelete: true)
                .Index(t => t.PlatformId)
                .Index(t => t.DataLinkId)
                .Index(t => t.PriorityId);
            
            CreateTable(
                "dbo.DataLinkImplementationPriority",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PlatformRole",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Service",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MeetingActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Deadline = c.DateTime(nullable: false),
                        Description = c.String(nullable: false),
                        SilenceProcedure = c.Boolean(nullable: false),
                        All = c.Boolean(nullable: false),
                        OpenClosed = c.Boolean(nullable: false),
                        Status = c.String(),
                        CarryOver = c.Boolean(nullable: false),
                        ActionItemId = c.Int(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        ReportAgendaItemId = c.Int(),
                        AgendaItemId = c.Int(),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ActionItem", t => t.ActionItemId, cascadeDelete: true)
                .ForeignKey("dbo.AgendaItem", t => t.AgendaItemId)
                .ForeignKey("dbo.Meeting", t => t.IntroducedAtMeeting_Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId)
                .ForeignKey("dbo.ReportAgendaItem", t => t.ReportAgendaItemId)
                .Index(t => t.ActionItemId)
                .Index(t => t.MeetingId)
                .Index(t => t.ReportAgendaItemId)
                .Index(t => t.AgendaItemId)
                .Index(t => t.IntroducedAtMeeting_Id);
            
            CreateTable(
                "dbo.ActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ActionItemNumber = c.Int(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.ActionItemNations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MeetingActionItemId = c.Int(nullable: false),
                        NationId = c.Int(nullable: false),
                        IsIncluded = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.NationId, cascadeDelete: true)
                .ForeignKey("dbo.MeetingActionItem", t => t.MeetingActionItemId, cascadeDelete: true)
                .Index(t => t.MeetingActionItemId)
                .Index(t => t.NationId);
            
            CreateTable(
                "dbo.HomePage",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GroupId = c.Int(),
                        WelcomeMessageHeader = c.String(),
                        WelcomeMessage = c.String(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.GroupId)
                .Index(t => t.GroupId, unique: true, name: "unique_group");
            
            CreateTable(
                "dbo.HomeGroupLinkModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        HomeGroupModelID = c.Int(nullable: false),
                        DisplayText = c.String(nullable: false),
                        RedirectLink = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.HomePage", t => t.HomeGroupModelID, cascadeDelete: true)
                .Index(t => t.HomeGroupModelID);
            
            CreateTable(
                "dbo.Agenda",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsClosed = c.Boolean(nullable: false),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.ActionItemResponse",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        MeetingActionItemId = c.Int(nullable: false),
                        RevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        IntroducedAtMeeting_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.IntroducedAtMeeting_Id)
                .ForeignKey("dbo.MeetingActionItem", t => t.MeetingActionItemId, cascadeDelete: true)
                .ForeignKey("dbo.Revision", t => t.RevisionId, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.MeetingActionItemId)
                .Index(t => t.RevisionId)
                .Index(t => t.IntroducedAtMeeting_Id);
            
            CreateTable(
                "dbo.AgendaReleasabilities",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Archived = c.Boolean(nullable: false),
                        Meeting_Id = c.Int(nullable: false),
                        Releasability_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id, cascadeDelete: true)
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .Index(t => t.Meeting_Id)
                .Index(t => t.Releasability_Id);
            
            CreateTable(
                "dbo.GlobalPermission",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Role = c.Int(nullable: false),
                        Permission = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => new { t.Role, t.Permission }, unique: true, name: "ix_role_permission_unique");
            
            CreateTable(
                "dbo.CmsGlobalRole",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(),
                        Role = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.UserId)
                .Index(t => new { t.Role, t.UserId }, unique: true, name: "ix_cmswiderole_user_role_unique");
            
            CreateTable(
                "dbo.DgwmWorkflow",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        State = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Document_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Document_Id)
                .Index(t => t.Document_Id);
            
            CreateTable(
                "dbo.DgwmWorkflowReviewLines",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ReviewerId = c.Int(),
                        Readonly = c.Boolean(nullable: false),
                        ReviewerType = c.Int(nullable: false),
                        ReviewLineState = c.Int(nullable: false),
                        Order = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        DgwmWorkflow_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.ReviewerId)
                .ForeignKey("dbo.DgwmWorkflow", t => t.DgwmWorkflow_Id)
                .Index(t => t.ReviewerId)
                .Index(t => t.DgwmWorkflow_Id);
            
            CreateTable(
                "dbo.DgwmWorkflowComments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(),
                        CommentTime = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        User_Id = c.Int(),
                        DgwmWorkflowReviewLine_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id)
                .ForeignKey("dbo.DgwmWorkflowReviewLines", t => t.DgwmWorkflowReviewLine_Id)
                .Index(t => t.User_Id)
                .Index(t => t.DgwmWorkflowReviewLine_Id);
            
            CreateTable(
                "dbo.ImsHeaderLogo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ImsDocumentTypeId = c.Int(nullable: false),
                        DisplayName = c.String(nullable: false, maxLength: 50),
                        ImageFileName = c.String(nullable: false, maxLength: 260),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentType", t => t.ImsDocumentTypeId, cascadeDelete: true)
                .Index(t => new { t.ImsDocumentTypeId, t.DisplayName }, unique: true, name: "ix_displayname_imsdocumenttype_unique")
                .Index(t => t.ImageFileName, unique: true, name: "ix_imagefilename_unique");
            
            CreateTable(
                "dbo.PasswordResets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Key = c.String(nullable: false),
                        DateTime = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        User_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.User_Id)
                .Index(t => t.User_Id);
            
            CreateTable(
                "dbo.CommunityNations",
                c => new
                    {
                        Community_Id = c.Int(nullable: false),
                        Nation_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Community_Id, t.Nation_Id })
                .ForeignKey("dbo.Community", t => t.Community_Id, cascadeDelete: true)
                .ForeignKey("dbo.Nation", t => t.Nation_Id, cascadeDelete: true)
                .Index(t => t.Community_Id)
                .Index(t => t.Nation_Id);
            
            CreateTable(
                "dbo.ReleasabilityCommunities",
                c => new
                    {
                        Releasability_Id = c.Int(nullable: false),
                        Community_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Releasability_Id, t.Community_Id })
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .ForeignKey("dbo.Community", t => t.Community_Id, cascadeDelete: true)
                .Index(t => t.Releasability_Id)
                .Index(t => t.Community_Id);
            
            CreateTable(
                "dbo.ReleasabilityNations",
                c => new
                    {
                        Releasability_Id = c.Int(nullable: false),
                        Nation_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Releasability_Id, t.Nation_Id })
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .ForeignKey("dbo.Nation", t => t.Nation_Id, cascadeDelete: true)
                .Index(t => t.Releasability_Id)
                .Index(t => t.Nation_Id);
            
            CreateTable(
                "dbo.OfficeSymbolNatoAgencies",
                c => new
                    {
                        OfficeSymbol_Id = c.Int(nullable: false),
                        NatoAgency_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.OfficeSymbol_Id, t.NatoAgency_Id })
                .ForeignKey("dbo.OfficeSymbol", t => t.OfficeSymbol_Id, cascadeDelete: true)
                .ForeignKey("dbo.NatoAgency", t => t.NatoAgency_Id, cascadeDelete: true)
                .Index(t => t.OfficeSymbol_Id)
                .Index(t => t.NatoAgency_Id);
            
            CreateTable(
                "dbo.ImsDocumentActionOfficers",
                c => new
                    {
                        ImsDocument_Id = c.Int(nullable: false),
                        ActionOfficer_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.ImsDocument_Id, t.ActionOfficer_Id })
                .ForeignKey("dbo.ImsDocument", t => t.ImsDocument_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.ActionOfficer_Id, cascadeDelete: true)
                .Index(t => t.ImsDocument_Id)
                .Index(t => t.ActionOfficer_Id);
            
            CreateTable(
                "dbo.Nation",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        ShortAbbreviation = c.String(nullable: false, maxLength: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.ShortAbbreviation, unique: true, name: "unique_ShortAbbreviation");
            
            CreateTable(
                "dbo.ChangeProposal",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        ChangeProposalGroup_Id = c.Int(),
                        ConfigurationItem_Id = c.Int(nullable: false),
                        EditionIncorporatedIn_Id = c.Int(),
                        TargetEdition_Id = c.Int(),
                        Number = c.Int(nullable: false),
                        CoordinatedImplementationRequired = c.Boolean(nullable: false),
                        NatoEffectiveDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .ForeignKey("dbo.ChangeProposalGroup", t => t.ChangeProposalGroup_Id)
                .ForeignKey("dbo.ConfigurationItem", t => t.ConfigurationItem_Id, cascadeDelete: true)
                .ForeignKey("dbo.ConfigurationItemEdition", t => t.EditionIncorporatedIn_Id)
                .ForeignKey("dbo.ConfigurationItemEdition", t => t.TargetEdition_Id)
                .Index(t => t.Id)
                .Index(t => t.ChangeProposalGroup_Id)
                .Index(t => t.ConfigurationItem_Id)
                .Index(t => t.EditionIncorporatedIn_Id)
                .Index(t => t.TargetEdition_Id);
            
            CreateTable(
                "dbo.CommentSheet",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        ChangeProposal_Id = c.Int(),
                        ChangeProposalGroupBase_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .ForeignKey("dbo.ChangeProposal", t => t.ChangeProposal_Id)
                .ForeignKey("dbo.ChangeProposalGroup", t => t.ChangeProposalGroupBase_Id)
                .Index(t => t.Id)
                .Index(t => t.ChangeProposal_Id)
                .Index(t => t.ChangeProposalGroupBase_Id);
            
            CreateTable(
                "dbo.NatoBody",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.SupportStaff",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.Paper",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.ImsDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        OriginatingUser_Id = c.Int(),
                        TargetSubstructure_Id = c.Int(),
                        FrenchTranslationRequired = c.Boolean(nullable: false),
                        EndOfCommentOrSilence = c.DateTime(),
                        ActionSheetRequired = c.Boolean(nullable: false),
                        Remarks = c.String(),
                        ActionType = c.Int(nullable: false),
                        Addressee = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Document", t => t.Id)
                .ForeignKey("dbo.User", t => t.OriginatingUser_Id)
                .ForeignKey("dbo.Group", t => t.TargetSubstructure_Id)
                .Index(t => t.Id)
                .Index(t => t.OriginatingUser_Id)
                .Index(t => t.TargetSubstructure_Id);
            
            CreateTable(
                "dbo.AC322",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Owner_Id = c.Int(),
                        RelatedDocument_Id = c.Int(),
                        SourceSubstructure_Id = c.Int(),
                        Year = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                        SubType = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .ForeignKey("dbo.Community", t => t.Owner_Id)
                .ForeignKey("dbo.AC322", t => t.RelatedDocument_Id)
                .ForeignKey("dbo.Group", t => t.SourceSubstructure_Id)
                .Index(t => t.Id)
                .Index(t => t.Owner_Id)
                .Index(t => t.RelatedDocument_Id)
                .Index(t => t.SourceSubstructure_Id);
            
            CreateTable(
                "dbo.Imstam",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Year = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.Nhqc3sDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Branch_Id = c.Int(nullable: false),
                        Year = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .ForeignKey("dbo.Branch", t => t.Branch_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.Branch_Id);
            
            CreateTable(
                "dbo.McmDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        TteNumber = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.ImsmDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.ImswmDocument",
                c => new
                    {
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ImswmDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.ImsmDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.McmDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Nhqc3sDocument", "Branch_Id", "dbo.Branch");
            DropForeignKey("dbo.Nhqc3sDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Imstam", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.AC322", "SourceSubstructure_Id", "dbo.Group");
            DropForeignKey("dbo.AC322", "RelatedDocument_Id", "dbo.AC322");
            DropForeignKey("dbo.AC322", "Owner_Id", "dbo.Community");
            DropForeignKey("dbo.AC322", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.ImsDocument", "TargetSubstructure_Id", "dbo.Group");
            DropForeignKey("dbo.ImsDocument", "OriginatingUser_Id", "dbo.User");
            DropForeignKey("dbo.ImsDocument", "Id", "dbo.Document");
            DropForeignKey("dbo.Paper", "Id", "dbo.Document");
            DropForeignKey("dbo.SupportStaff", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.NatoBody", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.CommentSheet", "ChangeProposalGroupBase_Id", "dbo.ChangeProposalGroup");
            DropForeignKey("dbo.CommentSheet", "ChangeProposal_Id", "dbo.ChangeProposal");
            DropForeignKey("dbo.CommentSheet", "Id", "dbo.Document");
            DropForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition");
            DropForeignKey("dbo.ChangeProposal", "EditionIncorporatedIn_Id", "dbo.ConfigurationItemEdition");
            DropForeignKey("dbo.ChangeProposal", "ConfigurationItem_Id", "dbo.ConfigurationItem");
            DropForeignKey("dbo.ChangeProposal", "ChangeProposalGroup_Id", "dbo.ChangeProposalGroup");
            DropForeignKey("dbo.ChangeProposal", "Id", "dbo.Document");
            DropForeignKey("dbo.Nation", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.PasswordResets", "User_Id", "dbo.User");
            DropForeignKey("dbo.ImsHeaderLogo", "ImsDocumentTypeId", "dbo.DocumentType");
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "DgwmWorkflow_Id", "dbo.DgwmWorkflow");
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflowComments", "DgwmWorkflowReviewLine_Id", "dbo.DgwmWorkflowReviewLines");
            DropForeignKey("dbo.DgwmWorkflowComments", "User_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflow", "Document_Id", "dbo.ImsDocument");
            DropForeignKey("dbo.CmsGlobalRole", "UserId", "dbo.User");
            DropForeignKey("dbo.AgendaReleasabilities", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.AgendaReleasabilities", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ActionItemResponse", "UserId", "dbo.User");
            DropForeignKey("dbo.ActionItemResponse", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.ActionItemResponse", "MeetingActionItemId", "dbo.MeetingActionItem");
            DropForeignKey("dbo.ActionItemResponse", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.Agenda", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.HomeGroupLinkModels", "HomeGroupModelID", "dbo.HomePage");
            DropForeignKey("dbo.HomePage", "GroupId", "dbo.Group");
            DropForeignKey("dbo.MeetingActionItem", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.MeetingActionItem", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.ActionItemNations", "MeetingActionItemId", "dbo.MeetingActionItem");
            DropForeignKey("dbo.ActionItemNations", "NationId", "dbo.DocumentOwner");
            DropForeignKey("dbo.MeetingActionItem", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.MeetingActionItem", "AgendaItemId", "dbo.AgendaItem");
            DropForeignKey("dbo.MeetingActionItem", "ActionItemId", "dbo.ActionItem");
            DropForeignKey("dbo.ActionItem", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.Platform", "ServiceId", "dbo.Service");
            DropForeignKey("dbo.Platform", "PlatformRoleId", "dbo.PlatformRole");
            DropForeignKey("dbo.Platform", "OwnerId", "dbo.DocumentOwner");
            DropForeignKey("dbo.DataLinkImplementationDetail", "PlatformId", "dbo.Platform");
            DropForeignKey("dbo.DataLinkImplementationDetail", "PriorityId", "dbo.DataLinkImplementationPriority");
            DropForeignKey("dbo.DataLinkImplementationDetail", "DataLinkId", "dbo.DataLink");
            DropForeignKey("dbo.DataLink", "CategoryId", "dbo.DataLinkCategories");
            DropForeignKey("dbo.ReportReference", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.ReportReference", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.ReportReference", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ReportAction", "ReportAgendaItemId", "dbo.ReportAgendaItem");
            DropForeignKey("dbo.ReportAction", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.ReportAgendaItem", "ReportSectionHeaderId", "dbo.ReportSectionHeader");
            DropForeignKey("dbo.ReportAgendaItem", "AgendaItemId", "dbo.AgendaItem");
            DropForeignKey("dbo.ReportSectionHeader", "ReportId", "dbo.Report");
            DropForeignKey("dbo.Report", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.AgendaItem", "SectionHeaderId", "dbo.SectionHeader");
            DropForeignKey("dbo.SectionHeader", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.References", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.References", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.References", "AgendaItemId", "dbo.AgendaItem");
            DropForeignKey("dbo.Action", "IntroducedAtMeeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.Action", "Agenda_Item_Id", "dbo.AgendaItem");
            DropForeignKey("dbo.VotingHistory", "SectionId", "dbo.Section");
            DropForeignKey("dbo.VotingHistory", "DocumentVotingId", "dbo.DocumentVotingLink");
            DropForeignKey("dbo.DocumentVotingLink", "RevisionId", "dbo.Revision");
            DropForeignKey("dbo.VotingPeriod", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.ImsDocumentActionOfficers", "ActionOfficer_Id", "dbo.User");
            DropForeignKey("dbo.ImsDocumentActionOfficers", "ImsDocument_Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Movement", "Section_Id", "dbo.Section");
            DropForeignKey("dbo.Movement", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.Movement", "ChangeProposal_Id", "dbo.ChangeProposal");
            DropForeignKey("dbo.ChangeProposalGroup", "Group_Id", "dbo.Group");
            DropForeignKey("dbo.Document", "Type_Id", "dbo.DocumentType");
            DropForeignKey("dbo.Revision", "Document_Id", "dbo.Document");
            DropForeignKey("dbo.Revision", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.Revision", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.File", "Type_Id", "dbo.FileType");
            DropForeignKey("dbo.Revision", "PublishedOriginalFile_Id", "dbo.File");
            DropForeignKey("dbo.Revision", "PublishedFile_Id", "dbo.File");
            DropForeignKey("dbo.Revision", "DraftFile_Id", "dbo.File");
            DropForeignKey("dbo.File", "Author_Id", "dbo.User");
            DropForeignKey("dbo.DocumentCollaborations", "Revision_Id", "dbo.Revision");
            DropForeignKey("dbo.DocumentCollaborations", "OriginatorUser_Id", "dbo.User");
            DropForeignKey("dbo.Collaborators", "DocumentCollaboration_Id", "dbo.DocumentCollaborations");
            DropForeignKey("dbo.Collaborators", "User_Id", "dbo.User");
            DropForeignKey("dbo.CollaborationMessage", "Collaboration_Id", "dbo.DocumentCollaborations");
            DropForeignKey("dbo.CollaborationMessage", "Author_Id", "dbo.User");
            DropForeignKey("dbo.Revision", "Classification_Id", "dbo.Classification");
            DropForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.ConfigurationItem", "GroupId", "dbo.Group");
            DropForeignKey("dbo.ConfigurationItemEdition", "ConfigurationItemId", "dbo.ConfigurationItem");
            DropForeignKey("dbo.ConfigurationItem", "CustodianId", "dbo.DocumentOwner");
            DropForeignKey("dbo.Group", "SupportStaff_Id", "dbo.SupportStaff");
            DropForeignKey("dbo.Group", "ParentId", "dbo.Group");
            DropForeignKey("dbo.Meeting", "HostId", "dbo.DocumentOwner");
            DropForeignKey("dbo.Meeting", "GroupId", "dbo.Group");
            DropForeignKey("dbo.Notification", "User_Id", "dbo.User");
            DropForeignKey("dbo.User", "NatoRankTitle_Id", "dbo.NatoRankTitle");
            DropForeignKey("dbo.User", "NatoGrade_Id", "dbo.NatoRankTitle");
            DropForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.NatoAgency", "SeniorNatoBodyId", "dbo.NatoBody");
            DropForeignKey("dbo.User", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropForeignKey("dbo.User", "Nationality_Id", "dbo.Nation");
            DropForeignKey("dbo.User", "MilitaryService_Id", "dbo.MilitaryService");
            DropForeignKey("dbo.User", "Country_Id", "dbo.Nation");
            DropForeignKey("dbo.User", "AssociatedBody_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Account", "UserId", "dbo.User");
            DropForeignKey("dbo.Account", "GroupId", "dbo.Group");
            DropForeignKey("dbo.AccountPermission", "AccountId", "dbo.Account");
            DropForeignKey("dbo.ReleasabilityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.ReleasabilityNations", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.ReleasabilityCommunities", "Community_Id", "dbo.Community");
            DropForeignKey("dbo.ReleasabilityCommunities", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.CommunityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.CommunityNations", "Community_Id", "dbo.Community");
            DropIndex("dbo.ImswmDocument", new[] { "Id" });
            DropIndex("dbo.ImsmDocument", new[] { "Id" });
            DropIndex("dbo.McmDocument", new[] { "Id" });
            DropIndex("dbo.Nhqc3sDocument", new[] { "Branch_Id" });
            DropIndex("dbo.Nhqc3sDocument", new[] { "Id" });
            DropIndex("dbo.Imstam", new[] { "Id" });
            DropIndex("dbo.AC322", new[] { "SourceSubstructure_Id" });
            DropIndex("dbo.AC322", new[] { "RelatedDocument_Id" });
            DropIndex("dbo.AC322", new[] { "Owner_Id" });
            DropIndex("dbo.AC322", new[] { "Id" });
            DropIndex("dbo.ImsDocument", new[] { "TargetSubstructure_Id" });
            DropIndex("dbo.ImsDocument", new[] { "OriginatingUser_Id" });
            DropIndex("dbo.ImsDocument", new[] { "Id" });
            DropIndex("dbo.Paper", new[] { "Id" });
            DropIndex("dbo.SupportStaff", new[] { "Id" });
            DropIndex("dbo.NatoBody", new[] { "Id" });
            DropIndex("dbo.CommentSheet", new[] { "ChangeProposalGroupBase_Id" });
            DropIndex("dbo.CommentSheet", new[] { "ChangeProposal_Id" });
            DropIndex("dbo.CommentSheet", new[] { "Id" });
            DropIndex("dbo.ChangeProposal", new[] { "TargetEdition_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "EditionIncorporatedIn_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "ConfigurationItem_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "ChangeProposalGroup_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "Id" });
            DropIndex("dbo.Nation", "unique_ShortAbbreviation");
            DropIndex("dbo.Nation", new[] { "Id" });
            DropIndex("dbo.ImsDocumentActionOfficers", new[] { "ActionOfficer_Id" });
            DropIndex("dbo.ImsDocumentActionOfficers", new[] { "ImsDocument_Id" });
            DropIndex("dbo.OfficeSymbolNatoAgencies", new[] { "NatoAgency_Id" });
            DropIndex("dbo.OfficeSymbolNatoAgencies", new[] { "OfficeSymbol_Id" });
            DropIndex("dbo.ReleasabilityNations", new[] { "Nation_Id" });
            DropIndex("dbo.ReleasabilityNations", new[] { "Releasability_Id" });
            DropIndex("dbo.ReleasabilityCommunities", new[] { "Community_Id" });
            DropIndex("dbo.ReleasabilityCommunities", new[] { "Releasability_Id" });
            DropIndex("dbo.CommunityNations", new[] { "Nation_Id" });
            DropIndex("dbo.CommunityNations", new[] { "Community_Id" });
            DropIndex("dbo.PasswordResets", new[] { "User_Id" });
            DropIndex("dbo.ImsHeaderLogo", "ix_imagefilename_unique");
            DropIndex("dbo.ImsHeaderLogo", "ix_displayname_imsdocumenttype_unique");
            DropIndex("dbo.DgwmWorkflowComments", new[] { "DgwmWorkflowReviewLine_Id" });
            DropIndex("dbo.DgwmWorkflowComments", new[] { "User_Id" });
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "DgwmWorkflow_Id" });
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "ReviewerId" });
            DropIndex("dbo.DgwmWorkflow", new[] { "Document_Id" });
            DropIndex("dbo.CmsGlobalRole", "ix_cmswiderole_user_role_unique");
            DropIndex("dbo.GlobalPermission", "ix_role_permission_unique");
            DropIndex("dbo.AgendaReleasabilities", new[] { "Releasability_Id" });
            DropIndex("dbo.AgendaReleasabilities", new[] { "Meeting_Id" });
            DropIndex("dbo.ActionItemResponse", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ActionItemResponse", new[] { "RevisionId" });
            DropIndex("dbo.ActionItemResponse", new[] { "MeetingActionItemId" });
            DropIndex("dbo.ActionItemResponse", new[] { "UserId" });
            DropIndex("dbo.Agenda", new[] { "MeetingId" });
            DropIndex("dbo.HomeGroupLinkModels", new[] { "HomeGroupModelID" });
            DropIndex("dbo.HomePage", "unique_group");
            DropIndex("dbo.ActionItemNations", new[] { "NationId" });
            DropIndex("dbo.ActionItemNations", new[] { "MeetingActionItemId" });
            DropIndex("dbo.ActionItem", new[] { "MeetingId" });
            DropIndex("dbo.MeetingActionItem", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.MeetingActionItem", new[] { "AgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.MeetingActionItem", new[] { "MeetingId" });
            DropIndex("dbo.MeetingActionItem", new[] { "ActionItemId" });
            DropIndex("dbo.DataLinkImplementationDetail", new[] { "PriorityId" });
            DropIndex("dbo.DataLinkImplementationDetail", new[] { "DataLinkId" });
            DropIndex("dbo.DataLinkImplementationDetail", new[] { "PlatformId" });
            DropIndex("dbo.Platform", new[] { "PlatformRoleId" });
            DropIndex("dbo.Platform", new[] { "OwnerId" });
            DropIndex("dbo.Platform", new[] { "ServiceId" });
            DropIndex("dbo.DataLink", new[] { "CategoryId" });
            DropIndex("dbo.ReportReference", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ReportReference", new[] { "RevisionId" });
            DropIndex("dbo.ReportReference", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.ReportAction", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.ReportAction", new[] { "ReportAgendaItemId" });
            DropIndex("dbo.ReportAgendaItem", new[] { "AgendaItemId" });
            DropIndex("dbo.ReportAgendaItem", new[] { "ReportSectionHeaderId" });
            DropIndex("dbo.Report", new[] { "MeetingId" });
            DropIndex("dbo.ReportSectionHeader", new[] { "ReportId" });
            DropIndex("dbo.SectionHeader", new[] { "MeetingId" });
            DropIndex("dbo.References", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.References", new[] { "RevisionId" });
            DropIndex("dbo.References", new[] { "AgendaItemId" });
            DropIndex("dbo.Action", new[] { "IntroducedAtMeeting_Id" });
            DropIndex("dbo.Action", new[] { "Agenda_Item_Id" });
            DropIndex("dbo.AgendaItem", new[] { "SectionHeaderId" });
            DropIndex("dbo.VotingHistory", new[] { "SectionId" });
            DropIndex("dbo.VotingHistory", new[] { "DocumentVotingId" });
            DropIndex("dbo.DocumentVotingLink", new[] { "RevisionId" });
            DropIndex("dbo.VotingPeriod", new[] { "MeetingId" });
            DropIndex("dbo.Section", "unique_order");
            DropIndex("dbo.Section", "unique_Name");
            DropIndex("dbo.Movement", new[] { "Section_Id" });
            DropIndex("dbo.Movement", new[] { "Meeting_Id" });
            DropIndex("dbo.Movement", new[] { "ChangeProposal_Id" });
            DropIndex("dbo.ChangeProposalGroup", new[] { "Group_Id" });
            DropIndex("dbo.File", new[] { "Type_Id" });
            DropIndex("dbo.File", new[] { "Author_Id" });
            DropIndex("dbo.Collaborators", new[] { "DocumentCollaboration_Id" });
            DropIndex("dbo.Collaborators", new[] { "User_Id" });
            DropIndex("dbo.CollaborationMessage", new[] { "Collaboration_Id" });
            DropIndex("dbo.CollaborationMessage", new[] { "Author_Id" });
            DropIndex("dbo.DocumentCollaborations", new[] { "Revision_Id" });
            DropIndex("dbo.DocumentCollaborations", new[] { "OriginatorUser_Id" });
            DropIndex("dbo.Revision", new[] { "Document_Id" });
            DropIndex("dbo.Revision", new[] { "Releasability_Id" });
            DropIndex("dbo.Revision", new[] { "Meeting_Id" });
            DropIndex("dbo.Revision", new[] { "PublishedOriginalFile_Id" });
            DropIndex("dbo.Revision", new[] { "PublishedFile_Id" });
            DropIndex("dbo.Revision", new[] { "DraftFile_Id" });
            DropIndex("dbo.Revision", new[] { "Classification_Id" });
            DropIndex("dbo.Document", new[] { "Type_Id" });
            DropIndex("dbo.Document", new[] { "Originator_Id" });
            DropIndex("dbo.DocumentNumberComponentOrdering", "unique_Order");
            DropIndex("dbo.ConfigurationItemEdition", new[] { "ConfigurationItemId" });
            DropIndex("dbo.ConfigurationItem", new[] { "GroupId" });
            DropIndex("dbo.ConfigurationItem", new[] { "CustodianId" });
            DropIndex("dbo.Meeting", new[] { "GroupId" });
            DropIndex("dbo.Meeting", new[] { "HostId" });
            DropIndex("dbo.Notification", new[] { "User_Id" });
            DropIndex("dbo.NatoRankTitle", "unique_Name");
            DropIndex("dbo.OfficeSymbol", "unique_Name");
            DropIndex("dbo.NatoAgency", "unique_Name");
            DropIndex("dbo.NatoAgency", new[] { "SeniorNatoBodyId" });
            DropIndex("dbo.MilitaryService", "unique_Abbreviation");
            DropIndex("dbo.MilitaryService", "unique_Name");
            DropIndex("dbo.User", new[] { "NatoRankTitle_Id" });
            DropIndex("dbo.User", new[] { "NatoGrade_Id" });
            DropIndex("dbo.User", new[] { "NatoAgency_Id" });
            DropIndex("dbo.User", new[] { "OfficeSymbol_Id" });
            DropIndex("dbo.User", new[] { "Nationality_Id" });
            DropIndex("dbo.User", new[] { "MilitaryService_Id" });
            DropIndex("dbo.User", new[] { "Country_Id" });
            DropIndex("dbo.User", new[] { "AssociatedBody_Id" });
            DropIndex("dbo.User", "unique_Email");
            DropIndex("dbo.AccountPermission", "ix_account_permission_unique");
            DropIndex("dbo.Account", "ix_account_user_group_unique");
            DropIndex("dbo.Group", new[] { "SupportStaff_Id" });
            DropIndex("dbo.Group", new[] { "ParentId" });
            DropIndex("dbo.Group", "unique_name");
            DropIndex("dbo.Classification", "unique_Name");
            DropIndex("dbo.Releasability", "unique_Name");
            DropIndex("dbo.Community", "unique_Abbreviation");
            DropIndex("dbo.Community", "unique_Name");
            DropIndex("dbo.DocumentOwner", "unique_name");
            DropIndex("dbo.DocumentOwner", "unique_Abbreviation");
            DropTable("dbo.ImswmDocument");
            DropTable("dbo.ImsmDocument");
            DropTable("dbo.McmDocument");
            DropTable("dbo.Nhqc3sDocument");
            DropTable("dbo.Imstam");
            DropTable("dbo.AC322");
            DropTable("dbo.ImsDocument");
            DropTable("dbo.Paper");
            DropTable("dbo.SupportStaff");
            DropTable("dbo.NatoBody");
            DropTable("dbo.CommentSheet");
            DropTable("dbo.ChangeProposal");
            DropTable("dbo.Nation");
            DropTable("dbo.ImsDocumentActionOfficers");
            DropTable("dbo.OfficeSymbolNatoAgencies");
            DropTable("dbo.ReleasabilityNations");
            DropTable("dbo.ReleasabilityCommunities");
            DropTable("dbo.CommunityNations");
            DropTable("dbo.PasswordResets");
            DropTable("dbo.ImsHeaderLogo");
            DropTable("dbo.DgwmWorkflowComments");
            DropTable("dbo.DgwmWorkflowReviewLines");
            DropTable("dbo.DgwmWorkflow");
            DropTable("dbo.CmsGlobalRole");
            DropTable("dbo.GlobalPermission");
            DropTable("dbo.AgendaReleasabilities");
            DropTable("dbo.ActionItemResponse");
            DropTable("dbo.Agenda");
            DropTable("dbo.HomeGroupLinkModels");
            DropTable("dbo.HomePage");
            DropTable("dbo.ActionItemNations");
            DropTable("dbo.ActionItem");
            DropTable("dbo.MeetingActionItem");
            DropTable("dbo.Service");
            DropTable("dbo.PlatformRole");
            DropTable("dbo.DataLinkImplementationPriority");
            DropTable("dbo.DataLinkImplementationDetail");
            DropTable("dbo.Platform");
            DropTable("dbo.DataLink");
            DropTable("dbo.DataLinkCategories");
            DropTable("dbo.ReportReference");
            DropTable("dbo.ReportAction");
            DropTable("dbo.ReportAgendaItem");
            DropTable("dbo.Report");
            DropTable("dbo.ReportSectionHeader");
            DropTable("dbo.SectionHeader");
            DropTable("dbo.References");
            DropTable("dbo.Action");
            DropTable("dbo.AgendaItem");
            DropTable("dbo.LogEntry");
            DropTable("dbo.VotingHistory");
            DropTable("dbo.DocumentVotingLink");
            DropTable("dbo.VotingPeriod");
            DropTable("dbo.Branch");
            DropTable("dbo.Section");
            DropTable("dbo.Movement");
            DropTable("dbo.ChangeProposalGroup");
            DropTable("dbo.DocumentType");
            DropTable("dbo.FileType");
            DropTable("dbo.File");
            DropTable("dbo.Collaborators");
            DropTable("dbo.CollaborationMessage");
            DropTable("dbo.DocumentCollaborations");
            DropTable("dbo.Revision");
            DropTable("dbo.Document");
            DropTable("dbo.DocumentNumberComponentOrdering");
            DropTable("dbo.ConfigurationItemEdition");
            DropTable("dbo.ConfigurationItem");
            DropTable("dbo.Meeting");
            DropTable("dbo.Notification");
            DropTable("dbo.NatoRankTitle");
            DropTable("dbo.OfficeSymbol");
            DropTable("dbo.NatoAgency");
            DropTable("dbo.MilitaryService");
            DropTable("dbo.User");
            DropTable("dbo.AccountPermission");
            DropTable("dbo.Account");
            DropTable("dbo.Group");
            DropTable("dbo.Classification");
            DropTable("dbo.Releasability");
            DropTable("dbo.Community");
            DropTable("dbo.DocumentOwner");
        }
    }
}
