using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.SharePoint;
using System;
using System.Linq;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;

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
            Directory.CreateDirectory("C:\\Logs");
            var logger = new NLogProxy("C:\\Logs", "TestScope");
            var spAuthCookie = SharePointHelper.GetAuthCookie("CMS_System", "B0rw3ll!", logger);
            var connection = ConfigurationManager.AppSettings["FileDirectoryPath"];
            var goodfile = new StreamWriter(new FileStream("C:\\Logs\\CompletedFiles.txt",FileMode.OpenOrCreate,FileAccess.Write));
            var badFile = new StreamWriter(new FileStream("C:\\Logs\\MissingFiles.txt",FileMode.OpenOrCreate,FileAccess.Write));
            var missingfile = new StreamWriter(new FileStream("C:\\Logs\\extraFiles.txt", FileMode.OpenOrCreate, FileAccess.Write));
            int i = 0;
            int goodFiles=0;
            int badFiles=0;
            bool notGood = true;

            Stopwatch timer = new Stopwatch();
            timer.Start();
            
            Console.Write(string.Format("\r{0} documents out of {1} Completed", i,fileNames.Count()));
            List<string> dirs = Directory.GetDirectories(connection,"*",SearchOption.AllDirectories).ToList();
            dirs.Add(connection);

            foreach (string name in fileNames)
            {
                foreach (var dir in dirs)
                {
                    if (File.Exists(string.Format("{0}/{1}", dir, name)))
                    {
                        goodfile.WriteLine(name);
                        SharePointFileHandler.CreateNewFile(name, "TDL CaT", dir, spAuthCookie, logger);
                        goodFiles++;
                        notGood = false;

                        File.Delete(string.Format("{0}/{1}", dir, name));
                    }
                }
                if (notGood)
                {
                    badFile.WriteLine(name);
                    badFiles++;
                }
                i++;
                Console.Write(string.Format("\r{0} documents out of {1} Completed", i, fileNames.Count()));
                notGood = true;
            }
            foreach (var dir in dirs)
            {
                var files = Directory.GetFiles(dir).ToList();
                foreach (string file in files)
                {
                    missingfile.WriteLine(file);
                }
            }
            goodfile.Close();
            badFile.Close();
            missingfile.Close();
            timer.Stop();

            Console.WriteLine(string.Format("\n\nTotal time taken: {0}", timer.Elapsed.ToString()));
            Console.WriteLine(string.Format("\n\n{0} Files successfully transferred",goodFiles));
            Console.WriteLine(string.Format("\n\n{0} Files failed to transfer",badFiles));
            Console.ReadLine();
        }
    }
}
