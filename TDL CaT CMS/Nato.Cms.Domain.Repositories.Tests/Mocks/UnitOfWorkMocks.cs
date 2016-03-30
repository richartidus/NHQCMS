using System.Collections.Generic;
using Moq;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Repositories.Tests.Mocks
{
    /// <summary>
    /// Mocked UnitOfWork objects for use in tests.
    /// </summary>
    public static class UnitOfWorkMocks
    {
        /// <summary>
        /// Gets a valid UnitOfWork.
        /// </summary>
        /// <remarks>
        /// Only functionality required at the time has been implemented.
        /// More Moq .Setup() may be required for further repositories.
        /// </remarks>
        /// <returns>UnitOfWork for use in tests.</returns>
        public static UnitOfWork GetValidUnitOfWork()
        {
            var mockAccounts = new List<Account>
            {
                AccountModels.GetValidAccount()
            };

            var mockUnitOfWork = new Mock<UnitOfWork>();
            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Account>().Get(false)).Returns(mockAccounts);

            return mockUnitOfWork.Object;
        }
    }
}
