using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.Mocks
{
    public static class UnitOfWorkMockExtensions
    {
        /// <summary>
        /// Registers the supplied repository with unit of work mock
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="unitOfWorkMock"></param>
        /// <param name="repository"></param>
        public static Mock<UnitOfWork> RegisterMockRepository<TEntity>(this Mock<UnitOfWork> unitOfWorkMock,
            GenericRepository<TEntity> repository) where TEntity: DataStoreEntityBase
        {
            unitOfWorkMock.Setup(uow => uow.GetRepository<TEntity>())
               .Returns(repository);

            return unitOfWorkMock;
        }

    }
}
