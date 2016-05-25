using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Workflows.Tests.Mocks
{
    public static class UnitOfWorkMockExtensions
    {
        /// <summary>
        /// Registers the supplied repository with unit of work mock
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="unitOfWorkMock"></param>
        /// <param name="repository"></param>
        public static Mock<UnitOfWork> RegisterMockRepository<TEntity>(
            this Mock<UnitOfWork> unitOfWorkMock,
            GenericRepository<TEntity> repository)
            where TEntity : DataStoreEntityBase
        {
            unitOfWorkMock.Setup(uow => uow.GetRepository<TEntity>())
                .Returns(repository);

            return unitOfWorkMock;
        }
    }
}
