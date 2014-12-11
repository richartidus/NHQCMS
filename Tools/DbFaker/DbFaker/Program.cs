using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace DbFaker
{
    class Program
    {
        static void Main(string[] args)
        {
            const int MIN_USER_COUNT = 1000;
            const int MAX_USER_COUNT = 2000;

            const int MIN_ACCOUNTS_PER_USER = 1;
            const int MAX_ACCOUNTS_PER_USER = 4;

            var random = new Random();

            int usersToGenerate = random.Next(MIN_USER_COUNT, MAX_USER_COUNT);

            var context = new CmsDbContext("CmsDbContext");
            var userRepository = new UserRepository(context);
            var nationRepository = new NationRepository(context);
            var accountRepository = new AccountRepository(context);
            var groupRepository = new GroupRepository(context);
            var rankTitleRepository = new NatoRankTitleRepository(context);

            int userCount = 0;
            while(true)
            {
                try
                {
                    var stopWatch = System.Diagnostics.Stopwatch.StartNew();

                    var user = new User
                    {
                        LastName = Faker.Name.GetLastName(),
                        FirstName = Faker.Name.GetFirstName(),
                        Organisation = Faker.Company.GetName(),
                        Position = Faker.Company.GetPosition(),
                        Email = Faker.Internet.GetEmail(),
                        AdditionalEmail = null,
                        Phone = getPhoneInValidFormat(Faker.PhoneNumber.GetPhoneNumber()),
                        Fax = null,
                        NsnDsn = null,
                        AdditionalAddressInfo = null,
                        HouseNo = null,
                        Street = Faker.Address.GetStreetName(),
                        City = Faker.Address.GetCity(),
                        State = Faker.Address.GetCountry(),
                        ZipCode = Faker.Address.GetZipCode(),
                        CreationToken = null
                    };

                    switch (random.Next(1, 5))
                    {
                        case 1:
                            user.Status = User.Statuses.Government;
                            user.NsnDsn = Convert.ToString(random.Next(1000000, 9999999));
                            if (random.Next(0, 2) == 1)
                            {
                                user.SubStatus = User.SubStatuses.Civilian;
                                user.NatoRankTitle = rankTitleRepository.Get().Where(nrt => nrt.RankOrTitle == NatoRankTitle.RankTitle.Title).OrderBy(r => Guid.NewGuid()).First();
                            }
                            else
                            {
                                user.SubStatus = User.SubStatuses.Military;
                                user.NatoRankTitle = rankTitleRepository.Get().Where(nrt => nrt.RankOrTitle == NatoRankTitle.RankTitle.Rank).OrderBy(r => Guid.NewGuid()).First();
                            }
                            break;
                        case 2:
                            user.Status = User.Statuses.Military;
                            user.NsnDsn = Convert.ToString(random.Next(1000000, 9999999));
                            user.NatoRankTitle = rankTitleRepository.Get().Where(nrt => nrt.RankOrTitle == NatoRankTitle.RankTitle.Rank).OrderBy(r => Guid.NewGuid()).First();
                            break;
                        case 3:
                            user.Status = User.Statuses.NATO;
                            user.NsnDsn = Convert.ToString(random.Next(1000000, 9999999));
                            if (random.Next(0, 2) == 1)
                            {
                                user.SubStatus = User.SubStatuses.Civilian;
                                user.NatoRankTitle = rankTitleRepository.Get().Where(nrt => nrt.RankOrTitle == NatoRankTitle.RankTitle.Title).OrderBy(r => Guid.NewGuid()).First();
                            }
                            else
                            {
                                user.SubStatus = User.SubStatuses.Military;
                                user.NatoRankTitle = rankTitleRepository.Get().Where(nrt => nrt.RankOrTitle == NatoRankTitle.RankTitle.Rank).OrderBy(r => Guid.NewGuid()).First();
                            }
                            break;
                        case 4:
                            user.Status = User.Statuses.Industry;
                            user.NatoRankTitle = rankTitleRepository.Get().Where(nrt => nrt.RankOrTitle == NatoRankTitle.RankTitle.Title).OrderBy(r => Guid.NewGuid()).First();
                            break;
                    }

                    switch (random.Next(1, 4))
                    {
                        case 1:
                            user.AdditionalAddressInfo = Faker.Address.GetSecondaryAddress();
                            break;
                        case 2:
                            user.HouseNo = Convert.ToString(random.Next(1, 150));
                            break;
                        case 3:
                            user.AdditionalAddressInfo = Faker.Address.GetSecondaryAddress();
                            user.HouseNo = Convert.ToString(random.Next(1, 150));
                            break;
                    }

                    if (random.Next(0, 2) == 1)
                    {
                        user.Fax = getPhoneInValidFormat(Faker.PhoneNumber.GetPhoneNumber());
                    }

                    if (random.Next(0, 2) == 1)
                    {
                        user.AdditionalEmail = Faker.Internet.GetEmail();
                    }

                    var nationality = nationRepository.Get().OrderBy(r => Guid.NewGuid()).First();
                    user.Nationality = nationality;
                    user.Country = nationality;

                    using (var transaction = userRepository.BeginTransaction())
                    {
                        try
                        {
                            userRepository.Save(user);

                            var accountsToCreate = random.Next(MIN_ACCOUNTS_PER_USER, MAX_ACCOUNTS_PER_USER);
                            for (int a = 0; a < accountsToCreate; a++)
                            {
                                var group = groupRepository.Get().OrderBy(r => Guid.NewGuid()).First();

                                var account = new Account
                                {
                                    ApprovedByHoD = true,
                                    ApprovedByManager = true,
                                    Group = group,
                                    Role = Account.Roles.User,
                                    Status = Account.AccountStatus.Activated,
                                    User = user
                                };

                                var hodmanagerdecider = random.Next(0, 10);
                                if (hodmanagerdecider == 1)
                                {
                                    account.Role = Account.Roles.HeadOfDelegation;
                                }
                                else if (hodmanagerdecider == 2)
                                {
                                    account.Role = Account.Roles.Manager;
                                }

                                accountRepository.Save(account);
                            }

                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            Console.WriteLine(ex.Message);
                        }
                    }

                    //Console.WriteLine(currentUser + "/" + usersToGenerate + " (" + Convert.ToString((double)stopWatch.Elapsed.Milliseconds / 1000) + "s)");
                    userCount++;
                    Console.WriteLine(userCount + " (" + Convert.ToString((double)stopWatch.Elapsed.Milliseconds / 1000) + "s)");
                    stopWatch.Stop();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        static string getPhoneInValidFormat(string value)
        {
            var phonenumber = Regex.Replace(value, @"[^0-9]", "");
            if(phonenumber.Length > 14){
                phonenumber = phonenumber.Remove(14);
            }
            return phonenumber;
        }
    }
}
