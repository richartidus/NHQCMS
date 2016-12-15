using System;
using System.Configuration;
using System.Linq;
using System.Web.Security;
using DocumentMigrationTool.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace DocumentMigrationTool.Migration
{
    static class UserCreator
    {
        public static void CreateInitialUser()
        {
            var username = ConfigurationManager.AppSettings["InitialUser_Username"];
            var password = ConfigurationManager.AppSettings["InitialUser_Password"];

            ConsoleHelpers.WriteTitle("Creating initial user");

            var country = Repositories.GetRepository<Nation>().Get(3);
            var nationality = Repositories.GetRepository<Nation>().Get(10);
            var rankTitle = Repositories.GetRepository<NatoRankTitle>().Get(41);
            var militaryService = Repositories.GetRepository<MilitaryService>().Get(5);
            var associatedBody = Repositories.GetRepository<SupportStaff>().Get(308);

            var aspUser = Membership.GetUser(username);

            Output.Write("Creating user {0} in Extranet Database... ", username);
            if (aspUser == null)
            {
                aspUser = Membership.CreateUser(username, password, username);
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                ConsoleHelpers.WriteWarningString(string.Format("Extranet user {0} already exists", username));
            }

            var cmsUser = Repositories.GetRepository<User>().Get(user => user.Email == username).FirstOrDefault();
            Output.Write("Creating user in CMS database using ASP.NET membership ID {0}... ", aspUser.ProviderUserKey.ToString());

            if (cmsUser == null)
            {
                cmsUser = new User
                {
                    AspNetMembershipId = Guid.Parse(aspUser.ProviderUserKey.ToString()),
                    SuperUser = true,
                    Organisation = "Data Link Support Staff",
                    Position = "DLSS",
                    FirstName = "Andreas",
                    LastName = "Kernchen",
                    Email = username,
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
                    MilitaryService = militaryService,
                    AssociatedBody = associatedBody,
                    Status = Statuses.NATO,
                    SubStatus = SubStatuses.Military,
                    NatoRankTitle = rankTitle
                };
                Repositories.GetRepository<User>().Save(cmsUser);
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                ConsoleHelpers.WriteWarningString("CMS user already exists");
            }

            Output.Write("Adding new user to TDL CaT... ");
            if (!Repositories.GetRepository<Account>().Get(account => account.UserId == cmsUser.Id).Any())
            {
                var account = new Account
                {
                    Approved = true,
                    User = cmsUser,
                    Group = Repositories.GetRepository<Group>().Get(group => group.Name == "TDL CaT").First(),
                    Role = AccountRole.GroupManager,
                    Status = AccountStatus.Activated,
                    RecieveEmailActionNotifications = true,
                    RecieveEmailInformationNotifications = true
                };
                Repositories.GetRepository<Account>().Save(account);
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                ConsoleHelpers.WriteWarningString("User already exists in TDL CaT");
            }

            if (SharePoint.Context == null)
            {
                throw new NullReferenceException("SharePoint.Context is null.");
            }

            Output.Write("Loading context web from SharePoint... ");
            var contextWeb = SharePoint.Context.Web;
            SharePoint.Context.Load(contextWeb);
            SharePoint.Context.ExecuteQuery();
            if (contextWeb == null)
            {
                throw new NullReferenceException("contextWeb is null.");
            }
            ConsoleHelpers.WriteSuccessString(string.Format("Done, got web {0}", contextWeb.Title));

            Output.Write("Loading user {0} from SharePoint... ", username);
            var spUser = contextWeb.EnsureUser(username);
            SharePoint.Context.Load(spUser);
            SharePoint.Context.ExecuteQuery();
            if (spUser == null)
            {
                throw new NullReferenceException("spUser is null.");
            }
            ConsoleHelpers.WriteSuccessString(string.Format("Done, got user {0}", spUser.UserId.NameId));

            Output.Write("Adding {0} to web {1} as a site user... ", spUser.UserId.NameId, contextWeb.Title);
            contextWeb.SiteUsers.AddUser(spUser);
            SharePoint.Context.ExecuteQuery();
            ConsoleHelpers.WriteSuccessString("Done");

            Output.Write("Loading web {0} owner group... ", contextWeb.Title);
            var ownerGroup = contextWeb.AssociatedOwnerGroup;
            SharePoint.Context.Load(ownerGroup);
            SharePoint.Context.ExecuteQuery();
            if (ownerGroup == null)
            {
                throw new NullReferenceException("ownerGroup is null.");
            }
            ConsoleHelpers.WriteSuccessString(string.Format("Done, got owner group {0}", ownerGroup.Title));

            Output.Write("Adding user {0} to {1}... ", spUser.UserId.NameId, ownerGroup.Title);
            ownerGroup.Users.AddUser(spUser);
            SharePoint.Context.ExecuteQuery();
            ConsoleHelpers.WriteSuccessString("Done");
        }
    }
}
