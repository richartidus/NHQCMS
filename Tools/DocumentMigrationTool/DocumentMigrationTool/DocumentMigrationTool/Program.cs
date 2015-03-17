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
using System.Web.Security;
using Nato.Cms.Models.Domain;

namespace DocumentMigrationTool
{
    class Program
    {
        static RepositoryFacade m_repositoryFacade;

        static void Main(string[] args)
        {
            try
            {
                GetRepositories();

                WriteTitle("Creating group sites");
                CreateSites();
                WriteTitle("Finished creating group sites");

                WriteTitle("Migrating documents");
                MigrateDocuments();
                WriteTitle("Finished migrating documents");

                WriteTitle("Creating initial user");
                CreateInitialUser();
                WriteTitle("Finished creating initial user");
            }
            catch (Exception exception)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(exception.Message);
                Console.ResetColor();
            }

            Console.Write("Press enter to exit.");
            Console.ReadLine();
        }

        static void MigrateDocuments()
        {
            var fileNames = m_repositoryFacade.FileBaseRepository.Get().Select(f => string.Format("{0}{1}", f.Name, f.FileType.FileExtension));
            Directory.CreateDirectory(ConfigurationManager.AppSettings["LogDirectoryPath"]);
            var logger = new NLogProxy(ConfigurationManager.AppSettings["LogDirectoryPath"], "TestScope");
            var spAuthCookie = SharePointHelper.GetAuthCookie("CMS_System", ConfigurationManager.AppSettings["SystemAccountPassword"], logger);
            var connection = ConfigurationManager.AppSettings["FileDirectoryPath"];
            var goodfile = new StreamWriter(new FileStream(ConfigurationManager.AppSettings["LogDirectoryPath"] + "CompletedFiles.txt", FileMode.OpenOrCreate, FileAccess.Write));
            var badFile = new StreamWriter(new FileStream(ConfigurationManager.AppSettings["LogDirectoryPath"] + "MissingFiles.txt", FileMode.OpenOrCreate, FileAccess.Write));
            var missingfile = new StreamWriter(new FileStream(ConfigurationManager.AppSettings["LogDirectoryPath"] + "extraFiles.txt", FileMode.OpenOrCreate, FileAccess.Write));
            int i = 0;
            int goodFiles = 0;
            int badFiles = 0;
            bool notGood = true;

            Stopwatch timer = new Stopwatch();
            timer.Start();

            Console.Write(string.Format("\r{0} documents out of {1} Completed", i, fileNames.Count()));
            List<string> dirs = Directory.GetDirectories(connection, "*", SearchOption.AllDirectories).ToList();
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

            Console.WriteLine(string.Format("\n\nDocument time taken: {0}", timer.Elapsed.ToString()));
            Console.WriteLine(string.Format("\n\n{0} Files successfully transferred", goodFiles));
            Console.WriteLine(string.Format("\n\n{0} Files failed to transfer", badFiles));
        }

        static void CreateInitialUser()
        {
            var nationality = m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>(10);
            var country = m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>(3);

            var aspUser = Membership.GetUser("KernchenA01");

            if (aspUser == null)
            {
                Console.Write("Creating user in Extranet Database... ");
                
                aspUser = Membership.CreateUser("KernchenA01", "xY047X6u", "kernchen.andreas@hq.nato.int");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Done");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Extranet user exists, skipping creation.");
            }

            var cmsUser = m_repositoryFacade.UserRepository.Get(user => user.Email == "kernchen.andreas@hq.nato.int").FirstOrDefault();
            if (cmsUser == null)
            {
                Console.Write("Creating user in CMS database... ");
                cmsUser = new User
                {
                    AspNetMembershipId = Guid.Parse(aspUser.ProviderUserKey.ToString()),
                    SuperUser = true,
                    Organisation = "Data Link Support Staff",
                    Position = "DLSS",
                    FirstName = "Andreas",
                    LastName = "Kernchen",
                    Email = "kernchen.andreas@hq.nato.int",
                    AdditionalEmail = "andreaskernchen@yahoo.de",
                    Phone = "3227075433",
                    NsnDsn = "255 5433",
                    AdditionalAddressInfo = "NATO HQ",
                    Street = "Boulevard Leopold III",
                    City = "Brussels",
                    ZipCode = "3080",
                    State = "Flanders",
                    Country = country,
                    Nationality = nationality,
                    Status = User.Statuses.NATO,
                    SubStatus = User.SubStatuses.Military
                };
                m_repositoryFacade.UserRepository.Save(cmsUser);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Done");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("CMS user exists, skipping creation.");
            }

            if (m_repositoryFacade.AccountRepository.Get(account => account.UserId == cmsUser.Id).Count() == 0)
            {
                Console.Write("Adding new user to TDL CaT... ");
                var account = new Account
                {
                    ApprovedByHoD = true,
                    ApprovedByManager = true,
                    User = cmsUser,
                    Group = m_repositoryFacade.GroupRepository.Get(group => group.Name == "TDL CaT").First(),
                    Role = Account.Roles.Manager,
                    Status = Account.AccountStatus.Activated
                };
                m_repositoryFacade.AccountRepository.Save(account);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Done");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("User exists in TDL CaT, skipping addition.");
            }

            Console.Write("Granting new user SharePoint permissions... ");
            SharePointAdmin.AddUserToSiteAsOwner("KernchenA01");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Done");
            Console.ResetColor();
        }

        static void CreateSites()
        {
            var siteLogPath = ConfigurationManager.AppSettings["LogDirectoryPath"] + "Group Site Creation Log.txt";
            var siteLog = new StreamWriter(new FileStream(siteLogPath, FileMode.OpenOrCreate, FileAccess.Write));
            siteLog.WriteLine("=== Group site creation started @ {0} ===", DateTime.Now.ToString());

            var groups = m_repositoryFacade.GroupRepository.Get();

            var currentGroup = 0;
            foreach (var group in groups)
            {
                currentGroup++;
                Console.Write("({0}/{1}) Creating site for group: {2}... ", currentGroup, groups.Count(), group.Name);

                try
                {
                    SharePointAdmin.CreateWeb(group.Name, string.Format("Site for the {0} group.", group.Name));

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Done\n");
                    Console.ResetColor();

                    siteLog.WriteLine("Site for group {0} created successfully.", group.Name);
                }
                catch (Exception exception)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("Failed!\n{0}\n\n", exception.Message);
                    Console.ResetColor();

                    siteLog.WriteLine("Unable to create site for group {0}: {1}", group.Name, exception.Message);
                }
            }

            siteLog.WriteLine("=== Group site creation finished @ {0} ===", DateTime.Now.ToString());
        }

        static void WriteTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(new string('=', title.Length + (4 * 2)));
            Console.WriteLine("=== {0} ===", title);
            Console.WriteLine(new string('=', title.Length + (4 * 2)));
            Console.ResetColor();
        }

        static void GetRepositories()
        {
            var context = new CmsDbContext("CmsDbContext");
            m_repositoryFacade = new RepositoryFacade(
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
        }
    }
}
