using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.OfficeSymbols
{
    /// <summary>
    /// Logic shared by unit tests for builders of <see cref="OfficeSymbol"/>.
    /// </summary>
    internal static class OfficeSymbolBuilderTestShared
    {
        /// <summary>
        /// Gets a prepared mock of <see cref="UnitOfWork"/> with required repositories set up.
        /// </summary>
        /// <returns>Prepared <see cref="UnitOfWork"/> mock.</returns>
        public static Mock<UnitOfWork> GetPreparedUnitOfWorkMock()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoAgencySetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockOfficeSymbolSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoWorkingStructureSetup().Object);

            return mockUnitOfWork;
        }

        /// <summary>
        /// Gets a prepared <see cref="UnitOfWork"/> with required repositories set up.
        /// </summary>
        /// <returns>Prepared <see cref="UnitOfWork"/>.</returns>
        public static UnitOfWork GetPreparedUnitOfWorkObject()
        {
            return GetPreparedUnitOfWorkMock().Object;
        }
    }
}
