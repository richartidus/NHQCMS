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
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using File = System.IO.File;
using User = Nato.Cms.Models.Domain.User;
using System.Web;

namespace DocumentMigrationTool
{
    class Program
    {
        private const string TEMPLATE_NAME = "NCMS";

        static RepositoryFacade m_repositoryFacade;

        private static Uri m_SharePointAddress;
        private static ClientContext m_SharePointContext;
        private static StreamWriter m_logStream;

        static void Main(string[] args)
        {
            try
            {
                InitLogging();
                GetRepositories();

                WriteTitle("Connecting to SharePoint site");
                VerifySite();
                WriteTitle("Connected to SharePoint site");

                WriteTitle("Creating group sites");
                CreateSites();
                WriteTitle("Finished creating group sites");

                //TODO: Finish this once documents are ready.
                //WriteTitle("Migrating documents");
                //MigrateDocuments();
                //WriteTitle("Finished migrating documents");

                //WriteTitle("Creating initial user");
                //CreateInitialUser();
                //WriteTitle("Finished creating initial user");

                Console.Write("Cleaning up... ");
                m_SharePointContext.Dispose();
                m_logStream.Close();
                WriteSuccessString("Done");
            }
            catch (Exception exception)
            {
                m_SharePointContext.Dispose();
                m_logStream.Close();

                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(exception.Message);
                Console.ResetColor();
            }

            Console.Write("Press enter to exit.");
            Console.ReadLine();
        }

        static void InitLogging()
        {
            var siteLogPath = ConfigurationManager.AppSettings["LogDirectoryPath"] + "Site Creation Log.txt";
            m_logStream = new StreamWriter(new FileStream(siteLogPath, FileMode.OpenOrCreate, FileAccess.Write));
        }

        static void VerifySite()
        {
            Console.Write("URL of the top-level SharePoint site: ");
            var enteredUrl = Console.ReadLine();

            if (!Uri.TryCreate(enteredUrl, UriKind.Absolute, out m_SharePointAddress))
            {
                throw new Exception("Entered URL is in an invalid format.");
            }

            var loginInfo = GetFormsAuthenticationLoginInfo();

            m_SharePointContext = new ClientContext(m_SharePointAddress);
            m_SharePointContext.AuthenticationMode = ClientAuthenticationMode.FormsAuthentication;
            m_SharePointContext.FormsAuthenticationLoginInfo = loginInfo;

            Console.Write("\nGetting SharePoint site... ");
            var topLevelSite = m_SharePointContext.Web;
            m_SharePointContext.Load(topLevelSite);
            m_SharePointContext.ExecuteQuery();
            WriteSuccessString("Done");

            Console.Write("Verifying top-level site template... ");
            if (topLevelSite.WebTemplate != TEMPLATE_NAME)
            {
                throw new Exception("Top level site is not using the correct NATO CMS site template.");
            }
            WriteSuccessString("OK");
        }

        static void WriteSuccessString(string str)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(str);
            Console.ResetColor();
        }

        static FormsAuthenticationLoginInfo GetFormsAuthenticationLoginInfo()
        {
            Console.Write("Enter CMS system account user name: ");
            var systemAccountUsername = Console.ReadLine();

            Console.Write("Enter CMS system account password: ");
            var systemAccountPassword = ReadPassword();

            var loginInfo = new FormsAuthenticationLoginInfo(systemAccountUsername, systemAccountPassword);
            return loginInfo;
        }

        /// <summary>
        /// http://stackoverflow.com/questions/3404421/password-masking-console-application
        /// </summary>
        /// <returns></returns>
        static string ReadPassword()
        {
            var key = default(ConsoleKeyInfo);
            var password = string.Empty;

            do
            {
                key = Console.ReadKey(true);

                // Backspace Should Not Work
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else
                {
                    if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        password = password.Substring(0, (password.Length - 1));
                        Console.Write("\b \b");
                    }
                }
            } while (key.Key != ConsoleKey.Enter);

            return password;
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
            var nationality = m_repositoryFacade.DocumentOwnerRepository.Get<Nation>(10);
            var country = m_repositoryFacade.DocumentOwnerRepository.Get<Nation>(3);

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
                    AddressLine1 = "NATO HQ",
                    AddressLine2 = "Boulevard Leopold III",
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
                    Approved = true,
                    Activated = true,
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
            WriteSuccessString("Done");
        }

        static void CreateSites()
        {
            m_logStream.WriteLine("=== Site creation started @ {0} ===", DateTime.Now);

            var topLevelSites = CreateContainerSites();
            CreateNationSites(topLevelSites.First(web => web.Title == "Nations"));
            CreateNatoBodySites(topLevelSites.First(web => web.Title == "NATO Bodies"));
            CreateSupportStaffSites(topLevelSites.First(web => web.Title == "Support Staffs"));
            CreateGroupSites(topLevelSites.First(web => web.Title == "Groups"));

            //var groups = m_repositoryFacade.GroupRepository.Get();

            //var currentGroup = 0;
            //foreach (var group in groups)
            //{
            //    currentGroup++;
            //    Console.Write("({0}/{1}) Creating site for group: {2}... ", currentGroup, groups.Count(), group.Name);

            //    try
            //    {
            //        SharePointAdmin.CreateWeb(group.Name, string.Format("Site for the {0} group.", group.Name));

            //        WriteSuccessString("Done");

            //        m_logStream.WriteLine("Site for group {0} created successfully.", group.Name);
            //    }
            //    catch (Exception exception)
            //    {
            //        Console.BackgroundColor = ConsoleColor.Red;
            //        Console.ForegroundColor = ConsoleColor.White;
            //        Console.Write("Failed!\n{0}\n\n", exception.Message);
            //        Console.ResetColor();

            //        m_logStream.WriteLine("Unable to create site for group {0}: {1}", group.Name, exception.Message);
            //    }
            //}

            m_logStream.WriteLine("=== Group site creation finished @ {0} ===", DateTime.Now);
        }

        static void CreateGroupSites(Web groupContainerWeb)
        {
            Console.Write("Getting \"Groups\" from CMS DB... ");
            var groups = m_repositoryFacade.GroupRepository.Get();
            WriteSuccessString("Done");

            foreach (var group in groups)
            {
                Console.Write("Creating group site \"{0}\"... ", group.Name);

                var webCreationInformation = new WebCreationInformation()
                {
                    Title = group.Name,
                    Description = string.Format("Site for {0} documents within the NATO CMS application.", group.Name),
                    WebTemplate = TEMPLATE_NAME + "#0",
                    Url = GetUrlOfString(group.Name),
                    UseSamePermissionsAsParentSite = true
                };

                var resultingWeb = groupContainerWeb.Webs.Add(webCreationInformation);
                m_SharePointContext.ExecuteQuery();

                if (resultingWeb == null)
                {
                    throw new Exception(string.Format("Unable to create group site '{0}'.", group.Name));
                }

                WriteSuccessString("Done");
            }
        }

        static void CreateNationSites(Web nationContainerWeb)
        {
            Console.Write("Getting \"Nations\" from CMS DB... ");
            var nations = m_repositoryFacade.DocumentOwnerRepository.Get<Nation>();
            WriteSuccessString("Done");

            foreach (var nation in nations)
            {
                Console.Write("Creating nation site \"{0}\"... ", nation.Name);

                var webCreationInformation = new WebCreationInformation()
                {
                    Title = nation.Name,
                    Description = string.Format("Site for {0} draft documents within the NATO CMS application.", nation.Name),
                    WebTemplate = TEMPLATE_NAME + "#1",
                    Url = GetUrlOfString(nation.Name),
                    UseSamePermissionsAsParentSite = true
                };

                var resultingWeb = nationContainerWeb.Webs.Add(webCreationInformation);
                m_SharePointContext.ExecuteQuery();

                if (resultingWeb == null)
                {
                    throw new Exception(string.Format("Unable to create nation site '{0}'.", nation.Name));
                }

                WriteSuccessString("Done");
            }
        }

        static void CreateNatoBodySites(Web natoBodiesContainerWeb)
        {
            Console.Write("Getting \"NATO Bodies\" from CMS DB... ");
            var natoBodies = m_repositoryFacade.DocumentOwnerRepository.Get<NatoBody>();
            WriteSuccessString("Done");

            foreach (var natoBody in natoBodies)
            {
                Console.Write("Creating NATO body site \"{0}\"... ", natoBody.Name);

                var webCreationInformation = new WebCreationInformation()
                {
                    Title = natoBody.Name,
                    Description = string.Format("Site for {0} draft documents within the NATO CMS application.", natoBody.Name),
                    WebTemplate = TEMPLATE_NAME + "#1",
                    Url = GetUrlOfString(natoBody.Name),
                    UseSamePermissionsAsParentSite = true
                };

                var resultingWeb = natoBodiesContainerWeb.Webs.Add(webCreationInformation);
                m_SharePointContext.ExecuteQuery();

                if (resultingWeb == null)
                {
                    throw new Exception(string.Format("Unable to create NATO body site '{0}'.", natoBody.Name));
                }

                WriteSuccessString("Done");
            }
        }

        static void CreateSupportStaffSites(Web supportStaffContainerWeb)
        {
            Console.Write("Getting \"Support Staff groups\" from CMS DB... ");
            var supportStaffs = m_repositoryFacade.DocumentOwnerRepository.Get<SupportStaff>();
            WriteSuccessString("Done");

            foreach (var supportStaff in supportStaffs)
            {
                Console.Write("Creating Support Staff site \"{0}\"... ", supportStaff.Name);

                var webCreationInformation = new WebCreationInformation()
                {
                    Title = supportStaff.Name,
                    Description = string.Format("Site for {0} draft documents within the NATO CMS application.", supportStaff.Name),
                    WebTemplate = TEMPLATE_NAME + "#1",
                    Url = GetUrlOfString(supportStaff.Name),
                    UseSamePermissionsAsParentSite = false
                };

                var resultingWeb = supportStaffContainerWeb.Webs.Add(webCreationInformation);
                m_SharePointContext.ExecuteQuery();

                if (resultingWeb == null)
                {
                    throw new Exception(string.Format("Unable to create Support Staff site '{0}'.", supportStaff.Name));
                }

                WriteSuccessString("Done");
            }
        }

        static List<Web> CreateContainerSites()
        {
            var containerSites = new[] { "Nations", "NATO Bodies", "Support Staffs", "Groups" };
            var createdWebs = new List<Web>();

            foreach (var containerSite in containerSites)
            {
                Console.Write("Creating container site \"{0}\"... ", containerSite);

                var webCreationInformation = new WebCreationInformation()
                {
                    Title = containerSite,
                    Description = string.Format("Container site for {0} within the NATO CMS application.", containerSite),
                    WebTemplate = TEMPLATE_NAME + "#1",
                    Url = GetUrlOfString(containerSite),
                    UseSamePermissionsAsParentSite = true
                };

                var resultingWeb = m_SharePointContext.Web.Webs.Add(webCreationInformation);
                m_SharePointContext.ExecuteQuery();

                if (resultingWeb == null)
                {
                    throw new Exception(string.Format("Unable to create container site '{0}'.", containerSite));
                }

                createdWebs.Add(resultingWeb);
                WriteSuccessString("Done");
            }

            return createdWebs;
        }

        static public string GetUrlOfString(string str)
        {
            var url = HttpUtility.UrlEncode(str.Replace(' ', '_').Replace('&', '_').Replace('/', '_'));

            return url;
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
                new DocumentOwnerRepository(context), 
                new FileBaseRepository(context),
                new SectionHeaderRepository(context),
                new AgendaItemRepository(context),
                new AgendaActionRepository(context),
                new AgendaReferenceRepository(context),
                new ReportSectionHeaderRepository(context), 
                new ReportAgendaItemRepository(context), 
                new ReportReferencesRepository(context), 
                new ReportActionsRepository(context), 
                new ReportRepository(context), 
                new AgendaRepository(context)
            );
        }
    }
}
