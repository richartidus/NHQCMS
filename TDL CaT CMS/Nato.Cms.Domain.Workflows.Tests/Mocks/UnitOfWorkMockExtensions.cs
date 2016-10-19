using System;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Workflows.Tests.Mocks
{
    /// <summary>
    /// Extension methods for the <see cref="Mock{UnitOfWork}"/> class.
    /// </summary>
    public static class UnitOfWorkMockExtensions
    {
        /// <summary>
        /// Registers the supplied repository with unit of work mock.
        /// </summary>
        /// <typeparam name="TEntity">The type of repository to register.</typeparam>
        /// <param name="unitOfWorkMock">The unit of work mock.</param>
        /// <param name="repository">The repository to register.</param>
        /// <returns>Mock Unit of work instance with a repository,</returns>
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
