using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Repositories.Tests.MockRepositories
{
    public static class MockAccountRepository
    {
        public static GenericRepository<Account> GetMockAccountRepository()
        {
            var mockRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Account>, Account>(
                AccountModels.GetAllMockAccounts());

            return mockRepository.Object;
        }
    }
}
