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

        /// <summary>
        /// Attach a mock repository to an existing unit of work mock instance.
        /// </summary>
        /// <typeparam name="T">Type of database entity <see cref="GenericRepository{TEntity}"/> to attach.</typeparam>
        /// <param name="unitofWorkMock">Existing unit of work instance.</param>
        /// <param name="mockingMethod">The function responsible for providing the repository.</param>
        /// <returns>Mock Unit of Work instance with a mock <see cref="GenericRepository{TEntity}"/> of the type provided attached.</returns>
        public static Mock<UnitOfWork> WithRepository<T>(this Mock<UnitOfWork> unitofWorkMock, Func<Mock<GenericRepository<T>>> mockingMethod)
            where T : DataStoreEntityBase
        {
            var repo = mockingMethod.Invoke();
            unitofWorkMock.RegisterMockRepository(repo.Object);

            return unitofWorkMock;
        }
    }
}
