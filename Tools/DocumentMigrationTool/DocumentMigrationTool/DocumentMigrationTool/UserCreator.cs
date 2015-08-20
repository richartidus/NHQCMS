using System;
using System.Linq;
using System.Web.Security;
using Nato.Cms.Models.Domain;
using System.Configuration;

namespace DocumentMigrationTool
{
    static class UserCreator
    {
        public static void CreateInitialUser()
        {
            var username = ConfigurationManager.AppSettings["InitialUser_Username"];
            var password = ConfigurationManager.AppSettings["InitialUser_Password"];
            var superUser = Convert.ToBoolean(ConfigurationManager.AppSettings["InitialUser_SuperUser"]);
            var firstName = ConfigurationManager.AppSettings["InitialUser_FirstName"];
            var lastName = ConfigurationManager.AppSettings["InitialUser_LastName"];
            var organisation = ConfigurationManager.AppSettings["InitialUser_Organisation"];
            var position = ConfigurationManager.AppSettings["InitialUser_Position"];
            var email = ConfigurationManager.AppSettings["InitialUser_Email"];
            var additionalEmail = ConfigurationManager.AppSettings["InitialUser_AdditionalEmail"];
            var phone = ConfigurationManager.AppSettings["InitialUser_Phone"];
            var nsnDsn = ConfigurationManager.AppSettings["InitialUser_NsnDsn"];
            var addressLine1 = ConfigurationManager.AppSettings["InitialUser_AddressLine1"];
            var addressLine2 = ConfigurationManager.AppSettings["InitialUser_AddressLine2"];
            var city = ConfigurationManager.AppSettings["InitialUser_City"];
            var zipCode = ConfigurationManager.AppSettings["InitialUser_ZipCode"];
            var state = ConfigurationManager.AppSettings["InitialUser_State"];
            var countryId = Convert.ToInt32(ConfigurationManager.AppSettings["InitialUser_Country"]);
            var nationalityId = Convert.ToInt32(ConfigurationManager.AppSettings["InitialUser_Nationality"]);
            var status = (User.Statuses) Convert.ToInt32(ConfigurationManager.AppSettings["InitialUser_Status"]);
            var subStatus = (User.SubStatuses) Convert.ToInt32(ConfigurationManager.AppSettings["InitialUser_SubStatus"]);

            ConsoleHelpers.WriteTitle("Creating initial user");

            var country = Repositories.GetRepository<Nation>().Get(countryId);
            var nationality = Repositories.GetRepository<Nation>().Get(nationalityId);

            var aspUser = Membership.GetUser(username);

            Output.Write("Creating user in Extranet Database... ");
            if (aspUser == null)
            {
                aspUser = Membership.CreateUser(username, password, email);
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                ConsoleHelpers.WriteWarningString("Extranet user already exists");
            }

            var cmsUser = Repositories.GetRepository<User>().Get(user => user.Email == email).FirstOrDefault();
            Output.Write("Creating user in CMS database... ");

            if (cmsUser == null)
            {
                cmsUser = new User
                {
                    AspNetMembershipId = Guid.Parse(aspUser.ProviderUserKey.ToString()),
                    SuperUser = superUser,
                    Organisation = organisation,
                    Position = position,
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    AdditionalEmail = additionalEmail,
                    Phone = phone,
                    NsnDsn = nsnDsn,
                    AddressLine1 = addressLine1,
                    AddressLine2 = addressLine2,
                    City = city,
                    ZipCode = zipCode,
                    State = state,
                    Country = country,
                    Nationality = nationality,
                    Status = status,
                    SubStatus = subStatus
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
                    Activated = true,
                    User = cmsUser,
                    Group = Repositories.GetRepository<Group>().Get(group => group.Name == "TDL CaT").First(),
                    Role = Account.Roles.Manager,
                    Status = Account.AccountStatus.Activated
                };
                Repositories.GetRepository<Account>().Save(account);
                ConsoleHelpers.WriteSuccessString("Done");
            }
            else
            {
                ConsoleHelpers.WriteWarningString("User already exists in TDL CaT");
            }

            Output.Write("Granting new user SharePoint permissions... ");

            var spUser = SharePoint.Context.Web.EnsureUser("KernchenA01");
            SharePoint.Context.Web.SiteUsers.AddUser(spUser);

            var ownerGroup = SharePoint.Context.Web.AssociatedOwnerGroup;
            ownerGroup.Users.AddUser(spUser);

            SharePoint.Context.ExecuteQuery();

            ConsoleHelpers.WriteSuccessString("Done");
        }
    }
}
