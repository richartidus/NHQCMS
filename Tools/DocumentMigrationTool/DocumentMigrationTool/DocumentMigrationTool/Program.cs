using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using User = Nato.Cms.Models.Domain.User;
using System.Web;
using System.Configuration;
using System.IO;
using System.Reflection;
using Nato.Cms.App.Web.Controllers;

namespace DocumentMigrationTool
{
    static class Program
    {
        private const string TEMPLATE_NAME = "NCMS";
        
        private const string SYSTEM_ACCOUNT_USERNAME = "CMS_System";

        private static Uri m_sharePointAddress;
        private static ClientContext m_sharePointContext;

        static void Main()
        {
            try
            {
                Console.WriteLine("NATO Document Migration Tool for CMS v{0}", typeof(Nato.Cms.App.Web.BundleConfig).Assembly.GetName().Version);
                Console.WriteLine("Using configuration file '{0}'.", Path.GetFileName(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile));
                Console.WriteLine();

                Output.Initialise();
                Repositories.Initialise();

                ConsoleHelpers.WriteTitle("Connecting to SharePoint site");
                VerifySite();
                ConsoleHelpers.WriteTitle("Connected to SharePoint site");

                ConsoleHelpers.WriteTitle("Creating group sites");
                CreateSites();
                ConsoleHelpers.WriteTitle("Finished creating group sites");

                ConsoleHelpers.WriteTitle("Creating initial user");
                CreateInitialUser();
                ConsoleHelpers.WriteTitle("Finished creating initial user");

                Output.Write("Cleaning up... ");
                m_sharePointContext.Dispose();

                Output.WriteLine("Done");
            }
            catch (ServerException spException)
            {
                ConsoleHelpers.SetErrorColours();

                Output.WriteLine(spException.Message);
                Output.WriteLine(spException.StackTrace);

                Output.WriteLine("HRESULT: {0}", spException.HResult);
                Output.WriteLine("Server error code: {0}", spException.ServerErrorCode);
                Output.WriteLine("Server error details: {0}", spException.ServerErrorDetails);
                Output.WriteLine("Server error trace correlation ID: {0}", spException.ServerErrorTraceCorrelationId);
                Output.WriteLine("Server error type name: {0}", spException.ServerErrorTypeName);
                Output.WriteLine("Server error value: {0}", spException.ServerErrorValue);
                Output.WriteLine("Server stack trace: {0}", spException.ServerStackTrace);
            }
            catch (Exception exception)
            {
                ConsoleHelpers.SetErrorColours();
                Output.WriteLine(exception.Message);
                Output.WriteLine(exception.StackTrace);
            }
            finally
            {
                if (m_sharePointContext != null)
                {
                    m_sharePointContext.Dispose();
                }
            }

            Console.ResetColor();
            Console.Write("Press enter to exit.");
            Console.ReadLine();
        }

        #region UserCreation
        static void CreateInitialUser()
        {
            var nationality = Repositories.GetRepository<Nation>().Get(10);
            var country = Repositories.GetRepository<Nation>().Get(3);

            var aspUser = Membership.GetUser("KernchenA01");

            if (aspUser == null)
            {
                Output.Write("Creating user in Extranet Database... ");
                
                aspUser = Membership.CreateUser("KernchenA01", "xY047X6u", "kernchen.andreas@hq.nato.int");
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                Output.WriteLine("Extranet user exists, skipping creation.");
            }

            var cmsUser = Repositories.GetRepository<User>().Get(user => user.Email == "kernchen.andreas@hq.nato.int").FirstOrDefault();
            if (cmsUser == null)
            {
                Output.Write("Creating user in CMS database... ");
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
                Repositories.GetRepository<User>().Save(cmsUser);
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                Output.WriteLine("CMS user exists, skipping creation.");
            }

            if (!Repositories.GetRepository<Account>().Get(account => account.UserId == cmsUser.Id).Any())
            {
                Output.Write("Adding new user to TDL CaT... ");
                var account = new Account
                {
                    Approved = true,
                    Activated = true,
                    User = cmsUser,
                    Group = Repositories.GetRepository<Nato.Cms.Models.Domain.Group>().Get(group => group.Name == "TDL CaT").First(),
                    Role = Account.Roles.Manager,
                    Status = Account.AccountStatus.Activated
                };
                Repositories.GetRepository<Account>().Save(account);
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                Output.WriteLine("User exists in TDL CaT, skipping addition.");
            }

            Output.Write("Granting new user SharePoint permissions... ");

            var spUser = m_sharePointContext.Web.EnsureUser("KernchenA01");
            m_sharePointContext.Web.SiteUsers.AddUser(spUser);

            var ownerGroup = m_sharePointContext.Web.AssociatedOwnerGroup;
            ownerGroup.Users.AddUser(spUser);

            m_sharePointContext.ExecuteQuery();

            ConsoleHelpers.WriteSuccessString("Done");
        }
        #endregion

        #region SiteCreation
        static void CreateSites()
        {
            //Logging.WriteLine("=== Site creation started @ {0} ===", DateTime.Now);

            var topLevelSites = CreateContainerSites();
            CreateNationSites(topLevelSites.First(web => web.Title == "Nations"));
            CreateNatoBodySites(topLevelSites.First(web => web.Title == "NATO Bodies"));
            CreateSupportStaffSites(topLevelSites.First(web => web.Title == "Support Staffs"));
            CreateGroupSites(topLevelSites.First(web => web.Title == "Groups"));

            //Logging.WriteLine("=== Group site creation finished @ {0} ===", DateTime.Now);
        }

        static void CreateGroupSites(Web groupContainerWeb)
        {
            Output.Write("Getting \"Groups\" from CMS DB... ");
            var groups = Repositories.GetRepository<Nato.Cms.Models.Domain.Group>().Get();
            ConsoleHelpers.WriteSuccessString("Done");

            foreach (var group in groups)
            {
                try
                {
                    Output.Write("Creating group site \"{0}\"... ", group.Name);

                    var webCreationInformation = new WebCreationInformation()
                    {
                        Title = group.Name,
                        Description =
                            string.Format("Site for {0} documents within the NATO CMS application.", group.Name),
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

                    ConsoleHelpers.WriteSuccessString("Done");
                }
                catch (ServerException spException)
                {
                    if (spException.ServerErrorCode == -2147024713)
                    {
                        ConsoleHelpers.WriteWarningString("Site already exists, skipping.");
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        static void CreateNationSites(Web nationContainerWeb)
        {
            Output.Write("Getting \"Nations\" from CMS DB... ");
            var nations = Repositories.GetRepository<Nation>().Get();
            ConsoleHelpers.WriteSuccessString("Done");

            foreach (var nation in nations)
            {
                Output.Write("Creating nation site \"{0}\"... ", nation.Name);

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

                ConsoleHelpers.WriteSuccessString("Done");
            }
        }

        static void CreateNatoBodySites(Web natoBodiesContainerWeb)
        {
            Output.Write("Getting \"NATO Bodies\" from CMS DB... ");
            var natoBodies = Repositories.GetRepository<NatoBody>().Get();
            ConsoleHelpers.WriteSuccessString("Done");

            foreach (var natoBody in natoBodies)
            {
                Output.Write("Creating NATO body site \"{0}\"... ", natoBody.Name);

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

                ConsoleHelpers.WriteSuccessString("Done");
            }
        }

        static void CreateSupportStaffSites(Web supportStaffContainerWeb)
        {
            Output.Write("Getting \"Support Staff groups\" from CMS DB... ");
            var supportStaffs = Repositories.GetRepository<SupportStaff>().Get();
            ConsoleHelpers.WriteSuccessString("Done");

            foreach (var supportStaff in supportStaffs)
            {
                Output.Write("Creating Support Staff site \"{0}\"... ", supportStaff.Name);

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

                ConsoleHelpers.WriteSuccessString("Done");
            }
        }

        static List<Web> CreateContainerSites()
        {
            var containerSites = new[] { "Nations", "NATO Bodies", "Support Staffs", "Groups" };
            var createdWebs = new List<Web>();

            foreach (var containerSite in containerSites)
            {
                try
                {
                    Output.Write("Creating container site \"{0}\"... ", containerSite);

                    var webCreationInformation = new WebCreationInformation()
                    {
                        Title = containerSite,
                        Description =
                            string.Format("Container site for {0} within the NATO CMS application.", containerSite),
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
                    ConsoleHelpers.WriteSuccessString("Done");
                }
                catch (ServerException spException)
                {
                    if (spException.ServerErrorCode == -2147024713)
                    {
                        ConsoleHelpers.WriteWarningString("Site exists, skipping.");
                    }
                    else
                    {
                        throw;
                    }
                }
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

            Output.Write("\nGetting SharePoint site... ");
            var topLevelSite = m_sharePointContext.Web;
            m_sharePointContext.Load(topLevelSite);
            m_sharePointContext.ExecuteQuery();
            ConsoleHelpers.WriteSuccessString("Done");

            Output.Write("Verifying top-level site template... ");
            if (topLevelSite.WebTemplate != TEMPLATE_NAME)
            {
                throw new Exception("Top level site is not using the correct NATO CMS site template.");
            }
            ConsoleHelpers.WriteSuccessString("OK");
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
        #endregion
    }
}
