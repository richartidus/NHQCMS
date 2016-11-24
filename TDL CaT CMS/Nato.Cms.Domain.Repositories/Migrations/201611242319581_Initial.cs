namespace Nato.Cms.Domain.Repositories.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.NatoWorkingStructure",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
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
                "dbo.OfficeSymbol",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 25),
                        IncludesNhqc3s = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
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
                        NatoAgency_Id = c.Int(),
                        NatoGrade_Id = c.Int(),
                        NatoRankTitle_Id = c.Int(),
                        OfficeSymbol_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.AssociatedBody_Id)
                .ForeignKey("dbo.Nation", t => t.Country_Id)
                .ForeignKey("dbo.MilitaryService", t => t.MilitaryService_Id)
                .ForeignKey("dbo.Nation", t => t.Nationality_Id)
                .ForeignKey("dbo.NatoAgency", t => t.NatoAgency_Id)
                .ForeignKey("dbo.NatoRankTitle", t => t.NatoGrade_Id)
                .ForeignKey("dbo.NatoRankTitle", t => t.NatoRankTitle_Id)
                .ForeignKey("dbo.OfficeSymbol", t => t.OfficeSymbol_Id)
                .Index(t => t.Email, unique: true, name: "unique_Email")
                .Index(t => t.AssociatedBody_Id)
                .Index(t => t.Country_Id)
                .Index(t => t.MilitaryService_Id)
                .Index(t => t.Nationality_Id)
                .Index(t => t.NatoAgency_Id)
                .Index(t => t.NatoGrade_Id)
                .Index(t => t.NatoRankTitle_Id)
                .Index(t => t.OfficeSymbol_Id);
            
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
                "dbo.Group",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200),
                        FullName = c.String(maxLength: 200),
                        GroupType = c.Byte(nullable: false),
                        DocumentPrefix = c.String(),
                        GroupLogoLocation = c.String(),
                        Archived = c.Boolean(nullable: false),
                        Parent_Id = c.Int(),
                        SupportStaff_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.Parent_Id)
                .ForeignKey("dbo.SupportStaff", t => t.SupportStaff_Id)
                .Index(t => t.Name, unique: true, name: "unique_name")
                .Index(t => t.Parent_Id)
                .Index(t => t.SupportStaff_Id);
            
            CreateTable(
                "dbo.ConfigurationItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Abbreviation = c.String(nullable: false, maxLength: 10),
                        Active = c.Boolean(nullable: false),
                        Dormant = c.Boolean(nullable: false),
                        CiOrder = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Custodian_Id = c.Int(nullable: false),
                        Group_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentOwner", t => t.Custodian_Id)
                .ForeignKey("dbo.Group", t => t.Group_Id, cascadeDelete: true)
                .Index(t => t.Custodian_Id)
                .Index(t => t.Group_Id);
            
            CreateTable(
                "dbo.ConfigurationItemEdition",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Active = c.Boolean(nullable: false),
                        CurrentBaseline = c.Boolean(nullable: false),
                        StatusOrder = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        ConfigurationItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ConfigurationItem", t => t.ConfigurationItem_Id, cascadeDelete: true)
                .Index(t => t.ConfigurationItem_Id);
            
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
                        Releasability_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Group", t => t.GroupId, cascadeDelete: true)
                .ForeignKey("dbo.DocumentOwner", t => t.HostId)
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id)
                .Index(t => t.HostId)
                .Index(t => t.GroupId)
                .Index(t => t.Releasability_Id);
            
            CreateTable(
                "dbo.Agenda",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        IsClosed = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.AgendaSectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        Archived = c.Boolean(nullable: false),
                        Agenda_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Agenda", t => t.Agenda_Id, cascadeDelete: true)
                .Index(t => t.Agenda_Id);
            
            CreateTable(
                "dbo.AgendaAgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        AgendaSectionHeader_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AgendaSectionHeader", t => t.AgendaSectionHeader_Id, cascadeDelete: true)
                .Index(t => t.AgendaSectionHeader_Id);
            
            CreateTable(
                "dbo.BaseActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Number = c.Int(nullable: false),
                        Description = c.String(nullable: false),
                        Deadline = c.DateTimeOffset(nullable: false, precision: 0),
                        SilentProcedure = c.Boolean(nullable: false),
                        IncludeAllActionees = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        CarriedOverFrom_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseActionItem", t => t.CarriedOverFrom_Id)
                .Index(t => t.CarriedOverFrom_Id);
            
            CreateTable(
                "dbo.ActionItemResponse",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreatedAt = c.DateTimeOffset(nullable: false, precision: 7),
                        Archived = c.Boolean(nullable: false),
                        ActionItem_Id = c.Int(nullable: false),
                        CreatedBy_Id = c.Int(),
                        Revision_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseActionItem", t => t.ActionItem_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.CreatedBy_Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id)
                .Index(t => t.ActionItem_Id)
                .Index(t => t.CreatedBy_Id)
                .Index(t => t.Revision_Id);
            
            CreateTable(
                "dbo.BaseAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 256),
                        Archived = c.Boolean(nullable: false),
                        CarriedOverFrom_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseAction", t => t.CarriedOverFrom_Id)
                .Index(t => t.CarriedOverFrom_Id);
            
            CreateTable(
                "dbo.RecordActionComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RecordActionItemState = c.Int(nullable: false),
                        Comment = c.String(),
                        Archived = c.Boolean(nullable: false),
                        RecordAction_Id = c.Int(nullable: false),
                        RecordActionItem_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordAction", t => t.RecordAction_Id)
                .ForeignKey("dbo.RecordActionItem", t => t.RecordActionItem_Id)
                .Index(t => t.RecordAction_Id)
                .Index(t => t.RecordActionItem_Id);
            
            CreateTable(
                "dbo.RecordAgendaItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        State = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordSectionHeader_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordSectionHeader", t => t.RecordSectionHeader_Id, cascadeDelete: true)
                .Index(t => t.RecordSectionHeader_Id);
            
            CreateTable(
                "dbo.RecordAgendaItemComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordAgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordAgendaItem", t => t.RecordAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.RecordAgendaItem_Id);
            
            CreateTable(
                "dbo.BaseReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        CarriedOverFrom_Id = c.Int(),
                        Revision_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseReference", t => t.CarriedOverFrom_Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id, cascadeDelete: true)
                .Index(t => t.CarriedOverFrom_Id)
                .Index(t => t.Revision_Id);
            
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
                        Document_Id = c.Int(nullable: false),
                        DraftFile_Id = c.Int(),
                        PublishedFile_Id = c.Int(),
                        PublishedOriginalFile_Id = c.Int(),
                        Meeting_Id = c.Int(),
                        Releasability_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Classification", t => t.Classification_Id, cascadeDelete: true)
                .ForeignKey("dbo.Document", t => t.Document_Id, cascadeDelete: true)
                .ForeignKey("dbo.File", t => t.DraftFile_Id)
                .ForeignKey("dbo.File", t => t.PublishedFile_Id)
                .ForeignKey("dbo.File", t => t.PublishedOriginalFile_Id)
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id)
                .ForeignKey("dbo.Releasability", t => t.Releasability_Id, cascadeDelete: true)
                .Index(t => t.Classification_Id)
                .Index(t => t.Document_Id)
                .Index(t => t.DraftFile_Id)
                .Index(t => t.PublishedFile_Id)
                .Index(t => t.PublishedOriginalFile_Id)
                .Index(t => t.Meeting_Id)
                .Index(t => t.Releasability_Id);
            
            CreateTable(
                "dbo.Classification",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
            CreateTable(
                "dbo.DocumentCollaborations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StartDate = c.DateTime(nullable: false),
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
                "dbo.Document",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false),
                        DocumentNumberBase = c.String(),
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
                "dbo.Ac322DocumentAnnex",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Ac322DocumentId = c.Int(nullable: false),
                        AttachedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AC322", t => t.Ac322DocumentId)
                .ForeignKey("dbo.Revision", t => t.AttachedRevisionId, cascadeDelete: true)
                .Index(t => new { t.Ac322DocumentId, t.AttachedRevisionId }, unique: true, name: "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            
            CreateTable(
                "dbo.Ac322DocumentEnclosure",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Ac322DocumentId = c.Int(nullable: false),
                        AttachedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AC322", t => t.Ac322DocumentId)
                .ForeignKey("dbo.Revision", t => t.AttachedRevisionId, cascadeDelete: true)
                .Index(t => new { t.Ac322DocumentId, t.AttachedRevisionId }, unique: true, name: "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            
            CreateTable(
                "dbo.ImsHeaderLogo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ImsDocumentTypeId = c.Int(nullable: false),
                        DisplayName = c.String(nullable: false, maxLength: 50),
                        ImageFileName = c.String(nullable: false, maxLength: 260),
                        DraftHeader = c.Boolean(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DocumentType", t => t.ImsDocumentTypeId, cascadeDelete: true)
                .Index(t => new { t.ImsDocumentTypeId, t.DisplayName }, unique: true, name: "ix_displayname_imsdocumenttype_unique")
                .Index(t => t.ImageFileName, unique: true, name: "ix_imagefilename_unique");
            
            CreateTable(
                "dbo.Ac322DocumentReference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Ac322DocumentId = c.Int(nullable: false),
                        AttachedRevisionId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AC322", t => t.Ac322DocumentId)
                .ForeignKey("dbo.Revision", t => t.AttachedRevisionId, cascadeDelete: true)
                .Index(t => new { t.Ac322DocumentId, t.AttachedRevisionId }, unique: true, name: "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            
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
            
            CreateTable(
                "dbo.RecordSectionHeader",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Position = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 256),
                        State = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        Record_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Record", t => t.Record_Id, cascadeDelete: true)
                .Index(t => t.Record_Id);
            
            CreateTable(
                "dbo.RecordSectionHeaderComment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Comment = c.String(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RecordSectionHeader_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RecordSectionHeader", t => t.RecordSectionHeader_Id, cascadeDelete: true)
                .Index(t => t.RecordSectionHeader_Id);
            
            CreateTable(
                "dbo.Record",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.Id)
                .Index(t => t.Id);
            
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
                "dbo.VotingPeriod",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PeriodStart = c.DateTimeOffset(nullable: false, precision: 7),
                        PeriodEnd = c.DateTimeOffset(nullable: false, precision: 7),
                        VotingAssociationDate = c.DateTimeOffset(nullable: false, precision: 7),
                        MeetingId = c.Int(nullable: false),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Meeting", t => t.MeetingId, cascadeDelete: true)
                .Index(t => t.MeetingId);
            
            CreateTable(
                "dbo.RevisionVotingPeriodLinkMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Start = c.DateTimeOffset(nullable: false, precision: 0),
                        End = c.DateTimeOffset(nullable: false, precision: 0),
                        Archived = c.Boolean(nullable: false),
                        Revision_Id = c.Int(nullable: false),
                        VotingPeriod_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Revision", t => t.Revision_Id, cascadeDelete: true)
                .ForeignKey("dbo.VotingPeriod", t => t.VotingPeriod_Id, cascadeDelete: true)
                .Index(t => t.Revision_Id)
                .Index(t => t.VotingPeriod_Id);
            
            CreateTable(
                "dbo.VotingHistory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NationId = c.Int(nullable: false),
                        SectionId = c.Int(nullable: false),
                        VoteDate = c.DateTime(nullable: false),
                        Archived = c.Boolean(nullable: false),
                        RevisionVotingPeriodLink_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.RevisionVotingPeriodLinkMap", t => t.RevisionVotingPeriodLink_Id, cascadeDelete: true)
                .ForeignKey("dbo.Section", t => t.SectionId, cascadeDelete: true)
                .Index(t => t.SectionId)
                .Index(t => t.RevisionVotingPeriodLink_Id);
            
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
                        Username = c.String(),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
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
                .ForeignKey("dbo.DocumentOwner", t => t.OwnerId)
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
                "dbo.DistributionList",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                        Archived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "unique_Name");
            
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
                "dbo.OfficeSymbolNatoBodies",
                c => new
                    {
                        OfficeSymbol_Id = c.Int(nullable: false),
                        NatoBody_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.OfficeSymbol_Id, t.NatoBody_Id })
                .ForeignKey("dbo.OfficeSymbol", t => t.OfficeSymbol_Id, cascadeDelete: true)
                .ForeignKey("dbo.NatoBody", t => t.NatoBody_Id, cascadeDelete: true)
                .Index(t => t.OfficeSymbol_Id)
                .Index(t => t.NatoBody_Id);
            
            CreateTable(
                "dbo.BaseActionItemDocumentOwnerExplicitlyIncluded",
                c => new
                    {
                        BaseActionItem_Id = c.Int(nullable: false),
                        DocumentOwner_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.BaseActionItem_Id, t.DocumentOwner_Id })
                .ForeignKey("dbo.BaseActionItem", t => t.BaseActionItem_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentOwner", t => t.DocumentOwner_Id, cascadeDelete: true)
                .Index(t => t.BaseActionItem_Id)
                .Index(t => t.DocumentOwner_Id);
            
            CreateTable(
                "dbo.BaseActionItemDocumentOwnerSelfExempt",
                c => new
                    {
                        BaseActionItem_Id = c.Int(nullable: false),
                        DocumentOwner_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.BaseActionItem_Id, t.DocumentOwner_Id })
                .ForeignKey("dbo.BaseActionItem", t => t.BaseActionItem_Id, cascadeDelete: true)
                .ForeignKey("dbo.DocumentOwner", t => t.DocumentOwner_Id, cascadeDelete: true)
                .Index(t => t.BaseActionItem_Id)
                .Index(t => t.DocumentOwner_Id);
            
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
                "dbo.MeetingAttendees",
                c => new
                    {
                        Meeting_Id = c.Int(nullable: false),
                        User_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Meeting_Id, t.User_Id })
                .ForeignKey("dbo.Meeting", t => t.Meeting_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.User_Id, cascadeDelete: true)
                .Index(t => t.Meeting_Id)
                .Index(t => t.User_Id);
            
            CreateTable(
                "dbo.DistributionListUsers",
                c => new
                    {
                        DistributionList_Id = c.Int(nullable: false),
                        User_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.DistributionList_Id, t.User_Id })
                .ForeignKey("dbo.DistributionList", t => t.DistributionList_Id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.User_Id, cascadeDelete: true)
                .Index(t => t.DistributionList_Id)
                .Index(t => t.User_Id);
            
            CreateTable(
                "dbo.NatoAgency",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        SeniorNatoBody_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NatoWorkingStructure", t => t.Id)
                .ForeignKey("dbo.NatoBody", t => t.SeniorNatoBody_Id)
                .Index(t => t.Id)
                .Index(t => t.SeniorNatoBody_Id);
            
            CreateTable(
                "dbo.DocumentOwner",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Abbreviation = c.String(nullable: false, maxLength: 10),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NatoWorkingStructure", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.Abbreviation, unique: true, name: "unique_Abbreviation");
            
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
                "dbo.AgendaReference",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        AgendaAgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseReference", t => t.Id)
                .ForeignKey("dbo.AgendaAgendaItem", t => t.AgendaAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.AgendaAgendaItem_Id);
            
            CreateTable(
                "dbo.RecordReference",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        RecordAgendaItem_Id = c.Int(nullable: false),
                        State = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseReference", t => t.Id)
                .ForeignKey("dbo.RecordAgendaItem", t => t.RecordAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.RecordAgendaItem_Id);
            
            CreateTable(
                "dbo.AgendaAction",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        AgendaActionItem_Id = c.Int(),
                        AgendaAgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseAction", t => t.Id)
                .ForeignKey("dbo.AgendaActionItem", t => t.AgendaActionItem_Id)
                .ForeignKey("dbo.AgendaAgendaItem", t => t.AgendaAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.AgendaActionItem_Id)
                .Index(t => t.AgendaAgendaItem_Id);
            
            CreateTable(
                "dbo.RecordAction",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        RecordActionItem_Id = c.Int(),
                        RecordAgendaItem_Id = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        State = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseAction", t => t.Id)
                .ForeignKey("dbo.RecordActionItem", t => t.RecordActionItem_Id)
                .ForeignKey("dbo.RecordAgendaItem", t => t.RecordAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.RecordActionItem_Id)
                .Index(t => t.RecordAgendaItem_Id);
            
            CreateTable(
                "dbo.AgendaActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        AgendaAction_Id = c.Int(nullable: false),
                        AgendaAgendaItem_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseActionItem", t => t.Id)
                .ForeignKey("dbo.AgendaAction", t => t.AgendaAction_Id)
                .ForeignKey("dbo.AgendaAgendaItem", t => t.AgendaAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.AgendaAction_Id)
                .Index(t => t.AgendaAgendaItem_Id);
            
            CreateTable(
                "dbo.RecordActionItem",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        RecordAction_Id = c.Int(nullable: false),
                        RecordAgendaItem_Id = c.Int(nullable: false),
                        State = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BaseActionItem", t => t.Id)
                .ForeignKey("dbo.RecordAction", t => t.RecordAction_Id)
                .ForeignKey("dbo.RecordAgendaItem", t => t.RecordAgendaItem_Id, cascadeDelete: true)
                .Index(t => t.Id)
                .Index(t => t.RecordAction_Id)
                .Index(t => t.RecordAgendaItem_Id);
            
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
            
            CreateTable(
                "dbo.AC322",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        CapabilityTeam_Id = c.Int(),
                        HeaderLogo_Id = c.Int(),
                        Owner_Id = c.Int(),
                        RelatedDocument_Id = c.Int(),
                        SubordinateGroup_Id = c.Int(),
                        Year = c.Int(nullable: false),
                        Number = c.Int(nullable: false),
                        SubType = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ImsDocument", t => t.Id)
                .ForeignKey("dbo.Group", t => t.CapabilityTeam_Id)
                .ForeignKey("dbo.ImsHeaderLogo", t => t.HeaderLogo_Id)
                .ForeignKey("dbo.Community", t => t.Owner_Id)
                .ForeignKey("dbo.AC322", t => t.RelatedDocument_Id)
                .ForeignKey("dbo.Group", t => t.SubordinateGroup_Id)
                .Index(t => t.Id)
                .Index(t => t.CapabilityTeam_Id)
                .Index(t => t.HeaderLogo_Id)
                .Index(t => t.Owner_Id)
                .Index(t => t.RelatedDocument_Id)
                .Index(t => t.SubordinateGroup_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AC322", "SubordinateGroup_Id", "dbo.Group");
            DropForeignKey("dbo.AC322", "RelatedDocument_Id", "dbo.AC322");
            DropForeignKey("dbo.AC322", "Owner_Id", "dbo.Community");
            DropForeignKey("dbo.AC322", "HeaderLogo_Id", "dbo.ImsHeaderLogo");
            DropForeignKey("dbo.AC322", "CapabilityTeam_Id", "dbo.Group");
            DropForeignKey("dbo.AC322", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.ImswmDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.ImsmDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.McmDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Nhqc3sDocument", "Branch_Id", "dbo.Branch");
            DropForeignKey("dbo.Nhqc3sDocument", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Imstam", "Id", "dbo.ImsDocument");
            DropForeignKey("dbo.ImsDocument", "TargetSubstructure_Id", "dbo.Group");
            DropForeignKey("dbo.ImsDocument", "OriginatingUser_Id", "dbo.User");
            DropForeignKey("dbo.ImsDocument", "Id", "dbo.Document");
            DropForeignKey("dbo.Paper", "Id", "dbo.Document");
            DropForeignKey("dbo.CommentSheet", "ChangeProposalGroupBase_Id", "dbo.ChangeProposalGroup");
            DropForeignKey("dbo.CommentSheet", "ChangeProposal_Id", "dbo.ChangeProposal");
            DropForeignKey("dbo.CommentSheet", "Id", "dbo.Document");
            DropForeignKey("dbo.ChangeProposal", "TargetEdition_Id", "dbo.ConfigurationItemEdition");
            DropForeignKey("dbo.ChangeProposal", "EditionIncorporatedIn_Id", "dbo.ConfigurationItemEdition");
            DropForeignKey("dbo.ChangeProposal", "ConfigurationItem_Id", "dbo.ConfigurationItem");
            DropForeignKey("dbo.ChangeProposal", "ChangeProposalGroup_Id", "dbo.ChangeProposalGroup");
            DropForeignKey("dbo.ChangeProposal", "Id", "dbo.Document");
            DropForeignKey("dbo.RecordActionItem", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordActionItem", "RecordAction_Id", "dbo.RecordAction");
            DropForeignKey("dbo.RecordActionItem", "Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.AgendaActionItem", "AgendaAgendaItem_Id", "dbo.AgendaAgendaItem");
            DropForeignKey("dbo.AgendaActionItem", "AgendaAction_Id", "dbo.AgendaAction");
            DropForeignKey("dbo.AgendaActionItem", "Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.RecordAction", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordAction", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropForeignKey("dbo.RecordAction", "Id", "dbo.BaseAction");
            DropForeignKey("dbo.AgendaAction", "AgendaAgendaItem_Id", "dbo.AgendaAgendaItem");
            DropForeignKey("dbo.AgendaAction", "AgendaActionItem_Id", "dbo.AgendaActionItem");
            DropForeignKey("dbo.AgendaAction", "Id", "dbo.BaseAction");
            DropForeignKey("dbo.RecordReference", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordReference", "Id", "dbo.BaseReference");
            DropForeignKey("dbo.AgendaReference", "AgendaAgendaItem_Id", "dbo.AgendaAgendaItem");
            DropForeignKey("dbo.AgendaReference", "Id", "dbo.BaseReference");
            DropForeignKey("dbo.SupportStaff", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.NatoBody", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Nation", "Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.DocumentOwner", "Id", "dbo.NatoWorkingStructure");
            DropForeignKey("dbo.NatoAgency", "SeniorNatoBody_Id", "dbo.NatoBody");
            DropForeignKey("dbo.NatoAgency", "Id", "dbo.NatoWorkingStructure");
            DropForeignKey("dbo.DistributionListUsers", "User_Id", "dbo.User");
            DropForeignKey("dbo.DistributionListUsers", "DistributionList_Id", "dbo.DistributionList");
            DropForeignKey("dbo.PasswordResets", "User_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "DgwmWorkflow_Id", "dbo.DgwmWorkflow");
            DropForeignKey("dbo.DgwmWorkflowReviewLines", "ReviewerId", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflowComments", "DgwmWorkflowReviewLine_Id", "dbo.DgwmWorkflowReviewLines");
            DropForeignKey("dbo.DgwmWorkflowComments", "User_Id", "dbo.User");
            DropForeignKey("dbo.DgwmWorkflow", "Document_Id", "dbo.ImsDocument");
            DropForeignKey("dbo.CmsGlobalRole", "UserId", "dbo.User");
            DropForeignKey("dbo.HomeGroupLinkModels", "HomeGroupModelID", "dbo.HomePage");
            DropForeignKey("dbo.HomePage", "GroupId", "dbo.Group");
            DropForeignKey("dbo.Platform", "ServiceId", "dbo.Service");
            DropForeignKey("dbo.Platform", "PlatformRoleId", "dbo.PlatformRole");
            DropForeignKey("dbo.Platform", "OwnerId", "dbo.DocumentOwner");
            DropForeignKey("dbo.DataLinkImplementationDetail", "PlatformId", "dbo.Platform");
            DropForeignKey("dbo.DataLinkImplementationDetail", "PriorityId", "dbo.DataLinkImplementationPriority");
            DropForeignKey("dbo.DataLinkImplementationDetail", "DataLinkId", "dbo.DataLink");
            DropForeignKey("dbo.DataLink", "CategoryId", "dbo.DataLinkCategories");
            DropForeignKey("dbo.VotingHistory", "SectionId", "dbo.Section");
            DropForeignKey("dbo.VotingHistory", "RevisionVotingPeriodLink_Id", "dbo.RevisionVotingPeriodLinkMap");
            DropForeignKey("dbo.RevisionVotingPeriodLinkMap", "VotingPeriod_Id", "dbo.VotingPeriod");
            DropForeignKey("dbo.RevisionVotingPeriodLinkMap", "Revision_Id", "dbo.Revision");
            DropForeignKey("dbo.VotingPeriod", "MeetingId", "dbo.Meeting");
            DropForeignKey("dbo.User", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropForeignKey("dbo.Notification", "User_Id", "dbo.User");
            DropForeignKey("dbo.User", "NatoRankTitle_Id", "dbo.NatoRankTitle");
            DropForeignKey("dbo.User", "NatoGrade_Id", "dbo.NatoRankTitle");
            DropForeignKey("dbo.User", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.User", "Nationality_Id", "dbo.Nation");
            DropForeignKey("dbo.User", "MilitaryService_Id", "dbo.MilitaryService");
            DropForeignKey("dbo.User", "Country_Id", "dbo.Nation");
            DropForeignKey("dbo.User", "AssociatedBody_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Account", "UserId", "dbo.User");
            DropForeignKey("dbo.Group", "SupportStaff_Id", "dbo.SupportStaff");
            DropForeignKey("dbo.Group", "Parent_Id", "dbo.Group");
            DropForeignKey("dbo.Meeting", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.Meeting", "HostId", "dbo.DocumentOwner");
            DropForeignKey("dbo.Meeting", "GroupId", "dbo.Group");
            DropForeignKey("dbo.MeetingAttendees", "User_Id", "dbo.User");
            DropForeignKey("dbo.MeetingAttendees", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.Agenda", "Id", "dbo.Meeting");
            DropForeignKey("dbo.AgendaAgendaItem", "AgendaSectionHeader_Id", "dbo.AgendaSectionHeader");
            DropForeignKey("dbo.ActionItemResponse", "Revision_Id", "dbo.Revision");
            DropForeignKey("dbo.ActionItemResponse", "CreatedBy_Id", "dbo.User");
            DropForeignKey("dbo.ActionItemResponse", "ActionItem_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.RecordAgendaItem", "RecordSectionHeader_Id", "dbo.RecordSectionHeader");
            DropForeignKey("dbo.RecordSectionHeader", "Record_Id", "dbo.Record");
            DropForeignKey("dbo.Record", "Id", "dbo.Meeting");
            DropForeignKey("dbo.RecordSectionHeaderComment", "RecordSectionHeader_Id", "dbo.RecordSectionHeader");
            DropForeignKey("dbo.RecordReferenceComment", "RecordReference_Id", "dbo.RecordReference");
            DropForeignKey("dbo.BaseReference", "Revision_Id", "dbo.Revision");
            DropForeignKey("dbo.Revision", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.Revision", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.File", "Type_Id", "dbo.FileType");
            DropForeignKey("dbo.Revision", "PublishedOriginalFile_Id", "dbo.File");
            DropForeignKey("dbo.Revision", "PublishedFile_Id", "dbo.File");
            DropForeignKey("dbo.Revision", "DraftFile_Id", "dbo.File");
            DropForeignKey("dbo.File", "Author_Id", "dbo.User");
            DropForeignKey("dbo.Ac322DocumentReference", "AttachedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Ac322DocumentReference", "Ac322DocumentId", "dbo.AC322");
            DropForeignKey("dbo.ImsHeaderLogo", "ImsDocumentTypeId", "dbo.DocumentType");
            DropForeignKey("dbo.Ac322DocumentEnclosure", "AttachedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Ac322DocumentEnclosure", "Ac322DocumentId", "dbo.AC322");
            DropForeignKey("dbo.Ac322DocumentAnnex", "AttachedRevisionId", "dbo.Revision");
            DropForeignKey("dbo.Ac322DocumentAnnex", "Ac322DocumentId", "dbo.AC322");
            DropForeignKey("dbo.ImsDocumentActionOfficers", "ActionOfficer_Id", "dbo.User");
            DropForeignKey("dbo.ImsDocumentActionOfficers", "ImsDocument_Id", "dbo.ImsDocument");
            DropForeignKey("dbo.Movement", "Section_Id", "dbo.Section");
            DropForeignKey("dbo.Movement", "Meeting_Id", "dbo.Meeting");
            DropForeignKey("dbo.Movement", "ChangeProposal_Id", "dbo.ChangeProposal");
            DropForeignKey("dbo.ChangeProposalGroup", "Group_Id", "dbo.Group");
            DropForeignKey("dbo.Document", "Type_Id", "dbo.DocumentType");
            DropForeignKey("dbo.Revision", "Document_Id", "dbo.Document");
            DropForeignKey("dbo.Document", "Originator_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.DocumentCollaborations", "Revision_Id", "dbo.Revision");
            DropForeignKey("dbo.DocumentCollaborations", "OriginatorUser_Id", "dbo.User");
            DropForeignKey("dbo.Collaborators", "DocumentCollaboration_Id", "dbo.DocumentCollaborations");
            DropForeignKey("dbo.Collaborators", "User_Id", "dbo.User");
            DropForeignKey("dbo.CollaborationMessage", "Collaboration_Id", "dbo.DocumentCollaborations");
            DropForeignKey("dbo.CollaborationMessage", "Author_Id", "dbo.User");
            DropForeignKey("dbo.Revision", "Classification_Id", "dbo.Classification");
            DropForeignKey("dbo.BaseReference", "CarriedOverFrom_Id", "dbo.BaseReference");
            DropForeignKey("dbo.RecordAgendaItemComment", "RecordAgendaItem_Id", "dbo.RecordAgendaItem");
            DropForeignKey("dbo.RecordActionComment", "RecordActionItem_Id", "dbo.RecordActionItem");
            DropForeignKey("dbo.RecordActionComment", "RecordAction_Id", "dbo.RecordAction");
            DropForeignKey("dbo.BaseAction", "CarriedOverFrom_Id", "dbo.BaseAction");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerSelfExempt", "BaseActionItem_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "DocumentOwner_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", "BaseActionItem_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.BaseActionItem", "CarriedOverFrom_Id", "dbo.BaseActionItem");
            DropForeignKey("dbo.AgendaSectionHeader", "Agenda_Id", "dbo.Agenda");
            DropForeignKey("dbo.ConfigurationItem", "Group_Id", "dbo.Group");
            DropForeignKey("dbo.ConfigurationItemEdition", "ConfigurationItem_Id", "dbo.ConfigurationItem");
            DropForeignKey("dbo.ConfigurationItem", "Custodian_Id", "dbo.DocumentOwner");
            DropForeignKey("dbo.Account", "GroupId", "dbo.Group");
            DropForeignKey("dbo.AccountPermission", "AccountId", "dbo.Account");
            DropForeignKey("dbo.OfficeSymbolNatoBodies", "NatoBody_Id", "dbo.NatoBody");
            DropForeignKey("dbo.OfficeSymbolNatoBodies", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "NatoAgency_Id", "dbo.NatoAgency");
            DropForeignKey("dbo.OfficeSymbolNatoAgencies", "OfficeSymbol_Id", "dbo.OfficeSymbol");
            DropForeignKey("dbo.ReleasabilityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.ReleasabilityNations", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.ReleasabilityCommunities", "Community_Id", "dbo.Community");
            DropForeignKey("dbo.ReleasabilityCommunities", "Releasability_Id", "dbo.Releasability");
            DropForeignKey("dbo.CommunityNations", "Nation_Id", "dbo.Nation");
            DropForeignKey("dbo.CommunityNations", "Community_Id", "dbo.Community");
            DropIndex("dbo.AC322", new[] { "SubordinateGroup_Id" });
            DropIndex("dbo.AC322", new[] { "RelatedDocument_Id" });
            DropIndex("dbo.AC322", new[] { "Owner_Id" });
            DropIndex("dbo.AC322", new[] { "HeaderLogo_Id" });
            DropIndex("dbo.AC322", new[] { "CapabilityTeam_Id" });
            DropIndex("dbo.AC322", new[] { "Id" });
            DropIndex("dbo.ImswmDocument", new[] { "Id" });
            DropIndex("dbo.ImsmDocument", new[] { "Id" });
            DropIndex("dbo.McmDocument", new[] { "Id" });
            DropIndex("dbo.Nhqc3sDocument", new[] { "Branch_Id" });
            DropIndex("dbo.Nhqc3sDocument", new[] { "Id" });
            DropIndex("dbo.Imstam", new[] { "Id" });
            DropIndex("dbo.ImsDocument", new[] { "TargetSubstructure_Id" });
            DropIndex("dbo.ImsDocument", new[] { "OriginatingUser_Id" });
            DropIndex("dbo.ImsDocument", new[] { "Id" });
            DropIndex("dbo.Paper", new[] { "Id" });
            DropIndex("dbo.CommentSheet", new[] { "ChangeProposalGroupBase_Id" });
            DropIndex("dbo.CommentSheet", new[] { "ChangeProposal_Id" });
            DropIndex("dbo.CommentSheet", new[] { "Id" });
            DropIndex("dbo.ChangeProposal", new[] { "TargetEdition_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "EditionIncorporatedIn_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "ConfigurationItem_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "ChangeProposalGroup_Id" });
            DropIndex("dbo.ChangeProposal", new[] { "Id" });
            DropIndex("dbo.RecordActionItem", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordActionItem", new[] { "RecordAction_Id" });
            DropIndex("dbo.RecordActionItem", new[] { "Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaAgendaItem_Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "AgendaAction_Id" });
            DropIndex("dbo.AgendaActionItem", new[] { "Id" });
            DropIndex("dbo.RecordAction", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordAction", new[] { "RecordActionItem_Id" });
            DropIndex("dbo.RecordAction", new[] { "Id" });
            DropIndex("dbo.AgendaAction", new[] { "AgendaAgendaItem_Id" });
            DropIndex("dbo.AgendaAction", new[] { "AgendaActionItem_Id" });
            DropIndex("dbo.AgendaAction", new[] { "Id" });
            DropIndex("dbo.RecordReference", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordReference", new[] { "Id" });
            DropIndex("dbo.AgendaReference", new[] { "AgendaAgendaItem_Id" });
            DropIndex("dbo.AgendaReference", new[] { "Id" });
            DropIndex("dbo.SupportStaff", new[] { "Id" });
            DropIndex("dbo.NatoBody", new[] { "Id" });
            DropIndex("dbo.Nation", "unique_ShortAbbreviation");
            DropIndex("dbo.Nation", new[] { "Id" });
            DropIndex("dbo.DocumentOwner", "unique_Abbreviation");
            DropIndex("dbo.DocumentOwner", new[] { "Id" });
            DropIndex("dbo.NatoAgency", new[] { "SeniorNatoBody_Id" });
            DropIndex("dbo.NatoAgency", new[] { "Id" });
            DropIndex("dbo.DistributionListUsers", new[] { "User_Id" });
            DropIndex("dbo.DistributionListUsers", new[] { "DistributionList_Id" });
            DropIndex("dbo.MeetingAttendees", new[] { "User_Id" });
            DropIndex("dbo.MeetingAttendees", new[] { "Meeting_Id" });
            DropIndex("dbo.ImsDocumentActionOfficers", new[] { "ActionOfficer_Id" });
            DropIndex("dbo.ImsDocumentActionOfficers", new[] { "ImsDocument_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerSelfExempt", new[] { "DocumentOwner_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerSelfExempt", new[] { "BaseActionItem_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", new[] { "DocumentOwner_Id" });
            DropIndex("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded", new[] { "BaseActionItem_Id" });
            DropIndex("dbo.OfficeSymbolNatoBodies", new[] { "NatoBody_Id" });
            DropIndex("dbo.OfficeSymbolNatoBodies", new[] { "OfficeSymbol_Id" });
            DropIndex("dbo.OfficeSymbolNatoAgencies", new[] { "NatoAgency_Id" });
            DropIndex("dbo.OfficeSymbolNatoAgencies", new[] { "OfficeSymbol_Id" });
            DropIndex("dbo.ReleasabilityNations", new[] { "Nation_Id" });
            DropIndex("dbo.ReleasabilityNations", new[] { "Releasability_Id" });
            DropIndex("dbo.ReleasabilityCommunities", new[] { "Community_Id" });
            DropIndex("dbo.ReleasabilityCommunities", new[] { "Releasability_Id" });
            DropIndex("dbo.CommunityNations", new[] { "Nation_Id" });
            DropIndex("dbo.CommunityNations", new[] { "Community_Id" });
            DropIndex("dbo.DistributionList", "unique_Name");
            DropIndex("dbo.PasswordResets", new[] { "User_Id" });
            DropIndex("dbo.DgwmWorkflowComments", new[] { "DgwmWorkflowReviewLine_Id" });
            DropIndex("dbo.DgwmWorkflowComments", new[] { "User_Id" });
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "DgwmWorkflow_Id" });
            DropIndex("dbo.DgwmWorkflowReviewLines", new[] { "ReviewerId" });
            DropIndex("dbo.DgwmWorkflow", new[] { "Document_Id" });
            DropIndex("dbo.CmsGlobalRole", "ix_cmswiderole_user_role_unique");
            DropIndex("dbo.GlobalPermission", "ix_role_permission_unique");
            DropIndex("dbo.HomeGroupLinkModels", new[] { "HomeGroupModelID" });
            DropIndex("dbo.HomePage", "unique_group");
            DropIndex("dbo.DataLinkImplementationDetail", new[] { "PriorityId" });
            DropIndex("dbo.DataLinkImplementationDetail", new[] { "DataLinkId" });
            DropIndex("dbo.DataLinkImplementationDetail", new[] { "PlatformId" });
            DropIndex("dbo.Platform", new[] { "PlatformRoleId" });
            DropIndex("dbo.Platform", new[] { "OwnerId" });
            DropIndex("dbo.Platform", new[] { "ServiceId" });
            DropIndex("dbo.DataLink", new[] { "CategoryId" });
            DropIndex("dbo.VotingHistory", new[] { "RevisionVotingPeriodLink_Id" });
            DropIndex("dbo.VotingHistory", new[] { "SectionId" });
            DropIndex("dbo.RevisionVotingPeriodLinkMap", new[] { "VotingPeriod_Id" });
            DropIndex("dbo.RevisionVotingPeriodLinkMap", new[] { "Revision_Id" });
            DropIndex("dbo.VotingPeriod", new[] { "MeetingId" });
            DropIndex("dbo.DocumentNumberComponentOrdering", "unique_Order");
            DropIndex("dbo.Notification", new[] { "User_Id" });
            DropIndex("dbo.NatoRankTitle", "unique_Name");
            DropIndex("dbo.MilitaryService", "unique_Abbreviation");
            DropIndex("dbo.MilitaryService", "unique_Name");
            DropIndex("dbo.Record", new[] { "Id" });
            DropIndex("dbo.RecordSectionHeaderComment", new[] { "RecordSectionHeader_Id" });
            DropIndex("dbo.RecordSectionHeader", new[] { "Record_Id" });
            DropIndex("dbo.RecordReferenceComment", new[] { "RecordReference_Id" });
            DropIndex("dbo.File", new[] { "Type_Id" });
            DropIndex("dbo.File", new[] { "Author_Id" });
            DropIndex("dbo.Ac322DocumentReference", "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            DropIndex("dbo.ImsHeaderLogo", "ix_imagefilename_unique");
            DropIndex("dbo.ImsHeaderLogo", "ix_displayname_imsdocumenttype_unique");
            DropIndex("dbo.Ac322DocumentEnclosure", "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            DropIndex("dbo.Ac322DocumentAnnex", "ix_Nato.Cms.Domain.Models.Ac322DocumentAttachments.Ac322DocumentAttachment_Ac322Document_AttachedRevision_unique");
            DropIndex("dbo.Section", "unique_order");
            DropIndex("dbo.Section", "unique_Name");
            DropIndex("dbo.Movement", new[] { "Section_Id" });
            DropIndex("dbo.Movement", new[] { "Meeting_Id" });
            DropIndex("dbo.Movement", new[] { "ChangeProposal_Id" });
            DropIndex("dbo.ChangeProposalGroup", new[] { "Group_Id" });
            DropIndex("dbo.Document", new[] { "Type_Id" });
            DropIndex("dbo.Document", new[] { "Originator_Id" });
            DropIndex("dbo.Collaborators", new[] { "DocumentCollaboration_Id" });
            DropIndex("dbo.Collaborators", new[] { "User_Id" });
            DropIndex("dbo.CollaborationMessage", new[] { "Collaboration_Id" });
            DropIndex("dbo.CollaborationMessage", new[] { "Author_Id" });
            DropIndex("dbo.DocumentCollaborations", new[] { "Revision_Id" });
            DropIndex("dbo.DocumentCollaborations", new[] { "OriginatorUser_Id" });
            DropIndex("dbo.Classification", "unique_Name");
            DropIndex("dbo.Revision", new[] { "Releasability_Id" });
            DropIndex("dbo.Revision", new[] { "Meeting_Id" });
            DropIndex("dbo.Revision", new[] { "PublishedOriginalFile_Id" });
            DropIndex("dbo.Revision", new[] { "PublishedFile_Id" });
            DropIndex("dbo.Revision", new[] { "DraftFile_Id" });
            DropIndex("dbo.Revision", new[] { "Document_Id" });
            DropIndex("dbo.Revision", new[] { "Classification_Id" });
            DropIndex("dbo.BaseReference", new[] { "Revision_Id" });
            DropIndex("dbo.BaseReference", new[] { "CarriedOverFrom_Id" });
            DropIndex("dbo.RecordAgendaItemComment", new[] { "RecordAgendaItem_Id" });
            DropIndex("dbo.RecordAgendaItem", new[] { "RecordSectionHeader_Id" });
            DropIndex("dbo.RecordActionComment", new[] { "RecordActionItem_Id" });
            DropIndex("dbo.RecordActionComment", new[] { "RecordAction_Id" });
            DropIndex("dbo.BaseAction", new[] { "CarriedOverFrom_Id" });
            DropIndex("dbo.ActionItemResponse", new[] { "Revision_Id" });
            DropIndex("dbo.ActionItemResponse", new[] { "CreatedBy_Id" });
            DropIndex("dbo.ActionItemResponse", new[] { "ActionItem_Id" });
            DropIndex("dbo.BaseActionItem", new[] { "CarriedOverFrom_Id" });
            DropIndex("dbo.AgendaAgendaItem", new[] { "AgendaSectionHeader_Id" });
            DropIndex("dbo.AgendaSectionHeader", new[] { "Agenda_Id" });
            DropIndex("dbo.Agenda", new[] { "Id" });
            DropIndex("dbo.Meeting", new[] { "Releasability_Id" });
            DropIndex("dbo.Meeting", new[] { "GroupId" });
            DropIndex("dbo.Meeting", new[] { "HostId" });
            DropIndex("dbo.ConfigurationItemEdition", new[] { "ConfigurationItem_Id" });
            DropIndex("dbo.ConfigurationItem", new[] { "Group_Id" });
            DropIndex("dbo.ConfigurationItem", new[] { "Custodian_Id" });
            DropIndex("dbo.Group", new[] { "SupportStaff_Id" });
            DropIndex("dbo.Group", new[] { "Parent_Id" });
            DropIndex("dbo.Group", "unique_name");
            DropIndex("dbo.AccountPermission", "ix_account_permission_unique");
            DropIndex("dbo.Account", "ix_account_user_group_unique");
            DropIndex("dbo.User", new[] { "OfficeSymbol_Id" });
            DropIndex("dbo.User", new[] { "NatoRankTitle_Id" });
            DropIndex("dbo.User", new[] { "NatoGrade_Id" });
            DropIndex("dbo.User", new[] { "NatoAgency_Id" });
            DropIndex("dbo.User", new[] { "Nationality_Id" });
            DropIndex("dbo.User", new[] { "MilitaryService_Id" });
            DropIndex("dbo.User", new[] { "Country_Id" });
            DropIndex("dbo.User", new[] { "AssociatedBody_Id" });
            DropIndex("dbo.User", "unique_Email");
            DropIndex("dbo.OfficeSymbol", "unique_Name");
            DropIndex("dbo.Releasability", "unique_Name");
            DropIndex("dbo.Community", "unique_Abbreviation");
            DropIndex("dbo.Community", "unique_Name");
            DropIndex("dbo.NatoWorkingStructure", "unique_Name");
            DropTable("dbo.AC322");
            DropTable("dbo.ImswmDocument");
            DropTable("dbo.ImsmDocument");
            DropTable("dbo.McmDocument");
            DropTable("dbo.Nhqc3sDocument");
            DropTable("dbo.Imstam");
            DropTable("dbo.ImsDocument");
            DropTable("dbo.Paper");
            DropTable("dbo.CommentSheet");
            DropTable("dbo.ChangeProposal");
            DropTable("dbo.RecordActionItem");
            DropTable("dbo.AgendaActionItem");
            DropTable("dbo.RecordAction");
            DropTable("dbo.AgendaAction");
            DropTable("dbo.RecordReference");
            DropTable("dbo.AgendaReference");
            DropTable("dbo.SupportStaff");
            DropTable("dbo.NatoBody");
            DropTable("dbo.Nation");
            DropTable("dbo.DocumentOwner");
            DropTable("dbo.NatoAgency");
            DropTable("dbo.DistributionListUsers");
            DropTable("dbo.MeetingAttendees");
            DropTable("dbo.ImsDocumentActionOfficers");
            DropTable("dbo.BaseActionItemDocumentOwnerSelfExempt");
            DropTable("dbo.BaseActionItemDocumentOwnerExplicitlyIncluded");
            DropTable("dbo.OfficeSymbolNatoBodies");
            DropTable("dbo.OfficeSymbolNatoAgencies");
            DropTable("dbo.ReleasabilityNations");
            DropTable("dbo.ReleasabilityCommunities");
            DropTable("dbo.CommunityNations");
            DropTable("dbo.DistributionList");
            DropTable("dbo.PasswordResets");
            DropTable("dbo.DgwmWorkflowComments");
            DropTable("dbo.DgwmWorkflowReviewLines");
            DropTable("dbo.DgwmWorkflow");
            DropTable("dbo.CmsGlobalRole");
            DropTable("dbo.GlobalPermission");
            DropTable("dbo.HomeGroupLinkModels");
            DropTable("dbo.HomePage");
            DropTable("dbo.Service");
            DropTable("dbo.PlatformRole");
            DropTable("dbo.DataLinkImplementationPriority");
            DropTable("dbo.DataLinkImplementationDetail");
            DropTable("dbo.Platform");
            DropTable("dbo.DataLink");
            DropTable("dbo.DataLinkCategories");
            DropTable("dbo.LogEntry");
            DropTable("dbo.VotingHistory");
            DropTable("dbo.RevisionVotingPeriodLinkMap");
            DropTable("dbo.VotingPeriod");
            DropTable("dbo.DocumentNumberComponentOrdering");
            DropTable("dbo.Notification");
            DropTable("dbo.NatoRankTitle");
            DropTable("dbo.MilitaryService");
            DropTable("dbo.Record");
            DropTable("dbo.RecordSectionHeaderComment");
            DropTable("dbo.RecordSectionHeader");
            DropTable("dbo.RecordReferenceComment");
            DropTable("dbo.FileType");
            DropTable("dbo.File");
            DropTable("dbo.Branch");
            DropTable("dbo.Ac322DocumentReference");
            DropTable("dbo.ImsHeaderLogo");
            DropTable("dbo.Ac322DocumentEnclosure");
            DropTable("dbo.Ac322DocumentAnnex");
            DropTable("dbo.Section");
            DropTable("dbo.Movement");
            DropTable("dbo.ChangeProposalGroup");
            DropTable("dbo.DocumentType");
            DropTable("dbo.Document");
            DropTable("dbo.Collaborators");
            DropTable("dbo.CollaborationMessage");
            DropTable("dbo.DocumentCollaborations");
            DropTable("dbo.Classification");
            DropTable("dbo.Revision");
            DropTable("dbo.BaseReference");
            DropTable("dbo.RecordAgendaItemComment");
            DropTable("dbo.RecordAgendaItem");
            DropTable("dbo.RecordActionComment");
            DropTable("dbo.BaseAction");
            DropTable("dbo.ActionItemResponse");
            DropTable("dbo.BaseActionItem");
            DropTable("dbo.AgendaAgendaItem");
            DropTable("dbo.AgendaSectionHeader");
            DropTable("dbo.Agenda");
            DropTable("dbo.Meeting");
            DropTable("dbo.ConfigurationItemEdition");
            DropTable("dbo.ConfigurationItem");
            DropTable("dbo.Group");
            DropTable("dbo.AccountPermission");
            DropTable("dbo.Account");
            DropTable("dbo.User");
            DropTable("dbo.OfficeSymbol");
            DropTable("dbo.Releasability");
            DropTable("dbo.Community");
            DropTable("dbo.NatoWorkingStructure");
        }
    }
}
