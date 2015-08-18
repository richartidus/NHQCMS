using System;
using System.Linq;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using User = Nato.Cms.Models.Domain.User;
using System.IO;

namespace DocumentMigrationTool
{
    static class Program
    {
        static void Main()
        {
            try
            {
                Console.WriteLine("NATO Document Migration Tool for CMS v{0}", typeof(Nato.Cms.App.Web.BundleConfig).Assembly.GetName().Version);
                Console.WriteLine("Using configuration file '{0}'.", Path.GetFileName(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile));
                Console.WriteLine();

                Output.Initialise();
                Repositories.Initialise();

                SharePoint.Initialise();
                SharePoint.VerifySite();

                SharePointSites.CreateSites();

                ConsoleHelpers.WriteTitle("Creating initial user");
                CreateInitialUser();
                ConsoleHelpers.WriteTitle("Finished creating initial user");

                Output.Write("Cleaning up... ");
                SharePoint.Dispose();
                ConsoleHelpers.WriteSuccessString("Done");

                ConsoleHelpers.WriteSuccessString("Migration completed successfully.");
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
                SharePoint.Dispose();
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

            var spUser = SharePoint.Context.Web.EnsureUser("KernchenA01");
            SharePoint.Context.Web.SiteUsers.AddUser(spUser);

            var ownerGroup = SharePoint.Context.Web.AssociatedOwnerGroup;
            ownerGroup.Users.AddUser(spUser);

            SharePoint.Context.ExecuteQuery();

            ConsoleHelpers.WriteSuccessString("Done");
        }
        #endregion
    }
}
