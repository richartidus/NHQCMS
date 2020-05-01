using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Repositories.Conventions;
using Nato.Cms.Domain.Repositories.ModelMapping;
using Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments;
using Nato.Cms.Domain.Repositories.ModelMapping.DistributionLists;
using Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports;
using Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories.ModelMapping.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories.ModelMapping.Nhqc3sDocumentAttachments;
using Nato.Cms.Domain.Repositories.ModelMapping.Voting;

namespace Nato.Cms.Domain.Repositories
{
    /// <summary>
    /// Db context specific to the CMS application
    /// </summary>
    public class CmsDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CmsDbContext"/> class.
        /// </summary>
        /// <param name="connectionName">Name of the connection in the web.config</param>
        public CmsDbContext(string connectionName)
            : base(connectionName)
        {
        }

        /// <summary>
        /// Override of the parent OnModelCreating method
        /// </summary>
        /// <param name="modelBuilder">Model Builder</param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            SetUpDatabaseEntityMaps(modelBuilder);
            SetUpDatabaseConventions(modelBuilder);

            modelBuilder.Entity<Ac322Document>()
                .HasMany<Group>(d => d.MultiRefs)
                .WithMany(g => g.Ac322Documents)
                .Map(dg =>
                {
                    dg.MapLeftKey("Ac322DocumentId");
                    dg.MapRightKey("MultiRefId");
                    dg.ToTable("Ac322DocumentMultiRef");
                });
        }

        /// <summary>
        /// Sets up the database entity mappings.
        /// </summary>
        /// <param name="modelBuilder">Model Builder</param>
        private void SetUpDatabaseEntityMaps(DbModelBuilder modelBuilder)
        {
            // NATO Working Structure entity configurations
            modelBuilder.Configurations.Add(new NatoWorkingStructureMap());
            modelBuilder.Configurations.Add(new NatoAgencyMap());
            modelBuilder.Configurations.Add(new DocumentOwnerMap());
            modelBuilder.Configurations.Add(new NationMap());
            modelBuilder.Configurations.Add(new NatoBodyMap());
            modelBuilder.Configurations.Add(new SupportStaffMap());
            modelBuilder.Configurations.Add(new MultinationalOrganisationMap());

            // Meeting entity configurations
            modelBuilder.Configurations.Add(new AgendaMap());
            modelBuilder.Configurations.Add(new RecordMap());

            // Section Headers
            modelBuilder.Configurations.Add(new AgendaSectionHeaderMap());
            modelBuilder.Configurations.Add(new RecordSectionHeaderMap());

            // Agenda Items
            modelBuilder.Configurations.Add(new AgendaAgendaItemMap());
            modelBuilder.Configurations.Add(new RecordAgendaItemMap());

            // References
            modelBuilder.Configurations.Add(new BaseReferenceMap());
            modelBuilder.Configurations.Add(new AgendaReferenceMap());
            modelBuilder.Configurations.Add(new RecordReferenceMap());

            // Actions
            modelBuilder.Configurations.Add(new BaseActionMap());
            modelBuilder.Configurations.Add(new AgendaActionMap());
            modelBuilder.Configurations.Add(new RecordActionMap());
            modelBuilder.Configurations.Add(new RecordActionCommentMap());

            // Action Items
            modelBuilder.Configurations.Add(new BaseActionItemMap());
            modelBuilder.Configurations.Add(new AgendaActionItemMap());
            modelBuilder.Configurations.Add(new RecordActionItemMap());

            // Other mappings
            modelBuilder.Configurations.Add(new CommunityMap());
            modelBuilder.Configurations.Add(new ClassificationMap());
            modelBuilder.Configurations.Add(new GroupMapping());
            modelBuilder.Configurations.Add(new ReleasabilityMap());
            modelBuilder.Configurations.Add(new ConfigurationItemMap());
            modelBuilder.Configurations.Add(new ConfigurationItemEditionMap());
            modelBuilder.Configurations.Add(new MeetingMap());
            modelBuilder.Configurations.Add(new MeetingAttendeeMap());
            modelBuilder.Configurations.Add(new DocumentNumberComponentOrderingMap());
            modelBuilder.Configurations.Add(new DocumentMap());
            modelBuilder.Configurations.Add(new NatoRankTitleMap());
            modelBuilder.Configurations.Add(new UserMap());
            modelBuilder.Configurations.Add(new SectionMap());
            modelBuilder.Configurations.Add(new ChangeProposalMap());
            modelBuilder.Configurations.Add(new MovementMap());
            modelBuilder.Configurations.Add(new CommentSheetMap());
            modelBuilder.Configurations.Add(new AccountMap());
            modelBuilder.Configurations.Add(new NotificationMap());
            modelBuilder.Configurations.Add(new VotingPeriodMap());
            modelBuilder.Configurations.Add(new RevisionVotingPeriodLinkMap());
            modelBuilder.Configurations.Add(new VotingHistoyMap());
            modelBuilder.Configurations.Add(new LogEntryMap());
            modelBuilder.Configurations.Add(new FileMap());
            modelBuilder.Configurations.Add(new RevisionMap());
            modelBuilder.Configurations.Add(new DataLinkCategoryMap());
            modelBuilder.Configurations.Add(new DataLinkMap());
            modelBuilder.Configurations.Add(new PlatformMap());
            modelBuilder.Configurations.Add(new DataLinkImplementationDetailMap());
            modelBuilder.Configurations.Add(new ServiceMap());
            modelBuilder.Configurations.Add(new DataLinkImplementationPriorityMap());
            modelBuilder.Configurations.Add(new PlatformRoleMap());
            modelBuilder.Configurations.Add(new PaperMap());
            modelBuilder.Configurations.Add(new HomeGroupModelMap());
            modelBuilder.Configurations.Add(new HomePageLinklMap());
            modelBuilder.Configurations.Add(new DocumentTypeMap());
            modelBuilder.Configurations.Add(new ActionItemResponseMap());
            modelBuilder.Configurations.Add(new FileTypeMap());
            modelBuilder.Configurations.Add(new ChangeProposalGroupBaseMapping());
            modelBuilder.Configurations.Add(new DocumentCollaborationMap());
            modelBuilder.Configurations.Add(new GlobalPermissionMap());
            modelBuilder.Configurations.Add(new AccountPermissionMap());
            modelBuilder.Configurations.Add(new Nhqc3sGlobalRoleMap());
            modelBuilder.Configurations.Add(new ImsDocumentMap());
            modelBuilder.Configurations.Add(new DgwmWorfklowMap());
            modelBuilder.Configurations.Add(new ImsHeaderLogoMap());
            modelBuilder.Configurations.Add(new ImstamDocumentMap());
            modelBuilder.Configurations.Add(new BranchModelMap());
            modelBuilder.Configurations.Add(new Nhqc3sDocumentMap());
            modelBuilder.Configurations.Add(new McmDocumentMap());
            modelBuilder.Configurations.Add(new ImsmDocumentMap());
            modelBuilder.Configurations.Add(new ImswmDocumentMap());
            modelBuilder.Configurations.Add(new PasswordResetMap());
            modelBuilder.Configurations.Add(new MilitaryServiceMap());
            modelBuilder.Configurations.Add(new CollaborationMessageMap());
            modelBuilder.Configurations.Add(new OfficeSymbolMap());
            modelBuilder.Configurations.Add(new GeneralDocumentMap());
            modelBuilder.Configurations.Add(new DocumentActionCommentMap());
            modelBuilder.Configurations.Add(new ImsDocumentViewConfigurationMap());
            modelBuilder.Configurations.Add(new UserSessionMap());
            modelBuilder.Configurations.Add(new ArchivedUserDetailsMap());

            // AC/322 Document Mappings
            modelBuilder.Configurations.Add(new Ac322DocumentMap());
            modelBuilder.Configurations.Add(new Ac322DocumentAnnexMap());
            modelBuilder.Configurations.Add(new Ac322DocumentEnclosureMap());
            modelBuilder.Configurations.Add(new Ac322DocumentReferenceMap());

            // NHQC3S Document Attachment Mappings
            modelBuilder.Configurations.Add(new Nhqc3sDocumentAnnexMap());
            modelBuilder.Configurations.Add(new Nhqc3sDocumentEnclosureMap());
            modelBuilder.Configurations.Add(new Nhqc3sDocumentReferenceMap());

            // DistributionList entity configuration
            modelBuilder.Configurations.Add(new DistributionListMap());

            // Additional Account Roles mapping.
            modelBuilder.Configurations.Add(new AdditionalAccountRoleMap());
        }

        /// <summary>
        /// Setup the conventions this database will use
        /// </summary>
        /// <param name="modelBuilder">Model builder to modify the conventions for</param>
        private void SetUpDatabaseConventions(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Add(new DateConvention());
            modelBuilder.Conventions.Remove(new PluralizingEntitySetNameConvention());
        }
    }
}
