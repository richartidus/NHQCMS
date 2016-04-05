using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Security;
using DocumentMigrationTool.Common;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace DocumentMigrationTool.SuperUserCreation
{
    static class SuperUserCreationMode
    {
        public static void Run()
        {
            ConsoleHelpers.WriteTitle("Running in SUPERUSER CREATION mode");
            
            Output.Write("Loading database models... ");
            var allNations = Repositories.GetRepository<Nation>().Get().OrderBy(nation => nation.Name);
            var allRanksOrTitles = Repositories.GetRepository<NatoRankTitle>().Get().OrderBy(rankTitle => rankTitle.Name);
            ConsoleHelpers.WriteSuccessString("Done");

            var userBeingCreated = new User
            {
                SuperUser = true
            };

            ReadDatabaseProperty("NATO Rank or Title: ", allRanksOrTitles, rankTitle => userBeingCreated.NatoRankTitle = rankTitle);
            ReadProperty("First name: ", firstName => userBeingCreated.FirstName = firstName);
            ReadProperty("Last name: ", lastName => userBeingCreated.LastName = lastName);
            ReadProperty("Organisation: ", organisation => userBeingCreated.Organisation = organisation);
            ReadProperty("Position: ", position => userBeingCreated.Position = position);
            ReadProperty("Email address (unique): ", email => userBeingCreated.Email = email);
            ReadProperty("Additional Email (optional): ", additionalEmail => userBeingCreated.AdditionalEmail = additionalEmail);
            ReadProperty("Phone (international format, numbers only [e.g. 441684377980]): ", phone => userBeingCreated.Phone = phone);
            ReadProperty("NATO / National Communication Network (optional): ", nsn => userBeingCreated.NsnDsn = nsn);
            ReadProperty("Address Line 1 (optional): ", addressLine => userBeingCreated.AddressLine1 = addressLine);
            ReadProperty("Address Line 2 (optional): ", addressLine => userBeingCreated.AddressLine2 = addressLine);
            ReadProperty("Address Line 3 (optional): ", addressLine => userBeingCreated.AddressLine3 = addressLine);
            ReadProperty("City: ", city => userBeingCreated.City = city);
            ReadProperty("State: ", state => userBeingCreated.State = state);
            ReadProperty("Zip Code: ", zipCode => userBeingCreated.ZipCode = zipCode);
            ReadDatabaseProperty("Country: ", allNations, country => userBeingCreated.Country = country);
            ReadDatabaseProperty("Nationality: ", allNations, nation => userBeingCreated.Nationality = nation);

            var password = ReadPassword();

            Console.Write("\nCreating user... ");
            
            var aspUser = Membership.CreateUser(userBeingCreated.Email, password, userBeingCreated.Email);
            userBeingCreated.AspNetMembershipId = Guid.Parse(aspUser.ProviderUserKey.ToString());
            Repositories.GetRepository<User>().Save(userBeingCreated);

            ConsoleHelpers.WriteSuccessString("Done");
            
            Output.Write("Adding new user to TDL CaT... ");
            if (!Repositories.GetRepository<Account>().Get(account => account.UserId == userBeingCreated.Id).Any())
            {
                var account = new Account
                {
                    Approved = true,
                    Activated = true,
                    User = userBeingCreated,
                    Group = Repositories.GetRepository<CapabilityTeam>().Get(group => group.Name == "TDL CaT").First(),
                    Role = Role.GroupManager,
                    Status = Account.AccountStatus.Activated,
                    RecieveEmailNotifications = true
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

            Output.Write("Loading user {0} from SharePoint... ", userBeingCreated.Email);
            var spUser = contextWeb.EnsureUser(userBeingCreated.Email);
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

            Console.WriteLine("User creation finished.");
        }

        private static string ReadPassword()
        {
            var password = string.Empty;
            var key = default(ConsoleKeyInfo);

            Console.Write("Enter password for new account: ");

            do
            {
                key = Console.ReadKey(true);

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

        private static void ReadDatabaseProperty<T>(string displayName, IEnumerable<T> allEntities, Action<T> targetProperty) where T : DataStoreEntityBase
        {
            Output.WriteLine("{0}", displayName);
            foreach (var databaseEntity in allEntities)
            {
                Output.WriteLine("{0} = {1}", databaseEntity.Id, databaseEntity);
            }

            var validInput = false;
            do
            {
                try
                {
                    Output.Write("Enter ID of a {0}", displayName);
                    var propertyValueId = Convert.ToInt32(Console.ReadLine());
                    targetProperty(Repositories.GetRepository<T>().Get(propertyValueId));

                    validInput = true;
                }
                catch (Exception exception)
                {
                    ConsoleHelpers.WriteWarningString(exception.Message);
                }
            } while (!validInput); 
        }

        private static void ReadProperty(string displayName, Action<string> targetProperty)
        {
            var validInput = false;
            do
            {
                try
                {
                    Output.Write(displayName);
                    var enteredValue = Console.ReadLine();
                    targetProperty(enteredValue);
                    validInput = true;
                }
                catch (Exception exception)
                {
                    ConsoleHelpers.WriteWarningString(exception.Message);
                }
                
            } while (!validInput);
        }
    }
}
