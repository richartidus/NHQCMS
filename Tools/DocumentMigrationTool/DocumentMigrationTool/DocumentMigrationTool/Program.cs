using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.SharePoint;
using System;
using System.Linq;
using System.Configuration;

namespace DocumentMigrationTool
{
    class Program
    {
        static void Main(string[] args)
        {
            var context = new CmsDbContext("CmsDbContext");
            var repositoryFacade = new RepositoryFacade(
                new GroupRepository(context),
                new MeetingRepository(context),
                new DocumentRepository(context),
                new ClassificationRepository(context),
                new DocumentNumberComponentOrderingRepository(context),
                new ConfigurationItemRepository(context),
                new DocumentTypeRepository(context),
                new ReleasabilityRepository(context),
                new UserRepository(context),
                new MovementHistoryRepository(context),
                new MovementRepository(context),
                new NatoRankTitleRepository(context),
                new CommunityRepository(context),
                new ConfigurationItemEditionRepository(context),
                new FileTypeRepository(context),
                new AccountRepository(context),
                new NotificationRepository(context),
                new VotingPeriodRepository(context),
                new DocumentVotingLinkRepository(context),
                new AccountRejectionRepository(context),
                new VotingHistoryRepository(context),
                new ParticipatingEntityRepository(context),
                new FileBaseRepository(context),
                new SectionHeaderRepository(context),
                new AgendaItemRepository(context),
                new AgendaActionRepository(context)
            );

            var fileNames = repositoryFacade.FileBaseRepository.Get().Select(f => string.Format("{0}{1}",f.Name,f.FileType.FileExtension));

            var logger = new NLogProxy("C:\\Logs", "TestScope");
            var spAuthCookie = SharePointHelper.GetAuthCookie("CMS_System", "B0rw3ll!", logger);

            var connection = ConfigurationManager.AppSettings["FileDirectoryPath"];

            foreach (string name in fileNames)
            {
                SharePointFileHandler.CreateNewFile(name, "TDL CaT", connection, spAuthCookie, logger);
            }
        }
    }
}
