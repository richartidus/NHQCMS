using Nato.Cms.Data;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using User = Nato.Cms.Models.Domain.User;
using System.Web;
using Nato.Cms.Domain.Repositories;
using System.Configuration;

namespace DocumentMigrationTool
{
    class Program
    {
        private const string TEMPLATE_NAME = "NCMS";
        private const string LOG_FILENAME = "Log.txt";
        private const string SYSTEM_ACCOUNT_USERNAME = "CMS_System";

        static UnitOfWork m_unitOfWork;

        private static Uri m_sharePointAddress;
        private static ClientContext m_sharePointContext;
        private static StreamWriter m_logStream;

        static void Main()
        {
            try
            {
                InitLogging();

                WriteTitle("Getting repositories");
                GetRepositories();
                WriteTitle("Got repositories");

                WriteTitle("Connecting to SharePoint site");
                VerifySite();
                WriteTitle("Connected to SharePoint site");

                WriteTitle("Creating group sites");
                CreateSites();
                WriteTitle("Finished creating group sites");

                WriteTitle("Creating initial user");
                CreateInitialUser();
                WriteTitle("Finished creating initial user");

                Console.Write("Cleaning up... ");
                m_sharePointContext.Dispose();
                m_logStream.Close();

                WriteSuccessString("Done");
            }
            catch (ServerException spException)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine(spException.Message);
                Console.WriteLine("HRESULT: {0}", spException.HResult);
                Console.WriteLine("Server error code: {0}", spException.ServerErrorCode);
                Console.WriteLine("Server error details: {0}", spException.ServerErrorDetails);
                Console.WriteLine("Server error trace correlation ID: {0}", spException.ServerErrorTraceCorrelationId);
                Console.WriteLine("Server error type name: {0}", spException.ServerErrorTypeName);
                Console.WriteLine("Server error value: {0}", spException.ServerErrorValue);
                Console.WriteLine("Server stack trace: {0}", spException.ServerStackTrace);
            }
            catch (Exception exception)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(exception.Message);
            }
            finally
            {
                if (m_sharePointContext != null)
                {
                    m_sharePointContext.Dispose();
                }
                if (m_logStream != null)
                {
                    m_logStream.Close();
                }
            }

            Console.ResetColor();
            Console.Write("Press enter to exit.");
            Console.ReadLine();
        }

        #region UserCreation
        static void CreateInitialUser()
        {
            var nationality = m_unitOfWork.GetRepository<Nation>().Get(10);
            var country = m_unitOfWork.GetRepository<Nation>().Get(3);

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

            var cmsUser = m_unitOfWork.GetRepository<User>().Get(user => user.Email == "kernchen.andreas@hq.nato.int").FirstOrDefault();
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
                m_unitOfWork.GetRepository<User>().Save(cmsUser);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Done");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("CMS user exists, skipping creation.");
            }

            if (!m_unitOfWork.GetRepository<Account>().Get(account => account.UserId == cmsUser.Id).Any())
            {
                Console.Write("Adding new user to TDL CaT... ");
                var account = new Account
                {
                    Approved = true,
                    Activated = true,
                    User = cmsUser,
                    Group = m_unitOfWork.GetRepository<Nato.Cms.Models.Domain.Group>().Get(group => group.Name == "TDL CaT").First(),
                    Role = Account.Roles.Manager,
                    Status = Account.AccountStatus.Activated
                };
                m_unitOfWork.GetRepository<Account>().Save(account);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Done");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("User exists in TDL CaT, skipping addition.");
            }

            Console.Write("Granting new user SharePoint permissions... ");

            var spUser = m_sharePointContext.Web.EnsureUser("KernchenA01");
            m_sharePointContext.Web.SiteUsers.AddUser(spUser);

            var ownerGroup = m_sharePointContext.Web.AssociatedOwnerGroup;
            ownerGroup.Users.AddUser(spUser);

            m_sharePointContext.ExecuteQuery();

            WriteSuccessString("Done");
        }
        #endregion

        #region SiteCreation
        static void CreateSites()
        {
            m_logStream.WriteLine("=== Site creation started @ {0} ===", DateTime.Now);

            var topLevelSites = CreateContainerSites();
            CreateNationSites(topLevelSites.First(web => web.Title == "Nations"));
            CreateNatoBodySites(topLevelSites.First(web => web.Title == "NATO Bodies"));
            CreateSupportStaffSites(topLevelSites.First(web => web.Title == "Support Staffs"));
            CreateGroupSites(topLevelSites.First(web => web.Title == "Groups"));

            m_logStream.WriteLine("=== Group site creation finished @ {0} ===", DateTime.Now);
        }

        static void CreateGroupSites(Web groupContainerWeb)
        {
            Console.Write("Getting \"Groups\" from CMS DB... ");
            var groups = m_unitOfWork.GetRepository<Nato.Cms.Models.Domain.Group>().Get();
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
                m_sharePointContext.ExecuteQuery();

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
            var nations = m_unitOfWork.GetRepository<Nation>().Get();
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
                m_sharePointContext.ExecuteQuery();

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
            var natoBodies = m_unitOfWork.GetRepository<NatoBody>().Get();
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
                m_sharePointContext.ExecuteQuery();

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
            var supportStaffs = m_unitOfWork.GetRepository<SupportStaff>().Get();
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
                    UseSamePermissionsAsParentSite = true
                };

                var resultingWeb = supportStaffContainerWeb.Webs.Add(webCreationInformation);
                m_sharePointContext.ExecuteQuery();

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

                var resultingWeb = m_sharePointContext.Web.Webs.Add(webCreationInformation);
                m_sharePointContext.ExecuteQuery();

                if (resultingWeb == null)
                {
                    throw new Exception(string.Format("Unable to create container site '{0}'.", containerSite));
                }

                createdWebs.Add(resultingWeb);
                WriteSuccessString("Done");
            }

            return createdWebs;
        }
        #endregion

        #region Helpers
        static void VerifySite()
        {
            var enteredUrl = ConfigurationManager.AppSettings["SharePoint_Site_Url"];

            if (!Uri.TryCreate(enteredUrl, UriKind.Absolute, out m_sharePointAddress))
            {
                throw new Exception("Entered URL is in an invalid format.");
            }

            var loginInfo = GetFormsAuthenticationLoginInfo();

            m_sharePointContext = new ClientContext(m_sharePointAddress);
            m_sharePointContext.AuthenticationMode = ClientAuthenticationMode.FormsAuthentication;
            m_sharePointContext.FormsAuthenticationLoginInfo = loginInfo;

            Console.Write("\nGetting SharePoint site... ");
            var topLevelSite = m_sharePointContext.Web;
            m_sharePointContext.Load(topLevelSite);
            m_sharePointContext.ExecuteQuery();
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
            var systemAccountPassword = ConfigurationManager.AppSettings["CMS_System_Password"];

            var loginInfo = new FormsAuthenticationLoginInfo(SYSTEM_ACCOUNT_USERNAME, systemAccountPassword);
            return loginInfo;
        }

        private static string GetUrlOfString(string str)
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
        #endregion

        #region Init
        static void GetRepositories()
        {
            var context = new CmsDbContext("CmsDbContext");
            m_unitOfWork = new UnitOfWork(context);
        }

        static void InitLogging()
        {
            m_logStream = new StreamWriter(new FileStream(LOG_FILENAME, FileMode.OpenOrCreate, FileAccess.Write));
        }
        #endregion
    }
}
