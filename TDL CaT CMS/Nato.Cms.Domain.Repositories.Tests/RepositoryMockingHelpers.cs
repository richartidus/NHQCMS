using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Tests
{
    /// <summary>
    /// Helper methods for mocking CMS repositories for use in tests
    /// </summary>
    public static class RepositoryMockingHelpers
    {
        /// <summary>
        /// Gets a mocked repository and sets it up to return the provided sample models.
        /// </summary>
        /// <typeparam name="TRepository">The type of repository to mock.</typeparam>
        /// <typeparam name="TModel">The model to use in the mock repository.</typeparam>
        /// <param name="samples">List of sample models that the repository will return.</param>
        /// <returns>Mocked repository containing passed samples.</returns>
        public static Mock<TRepository> GetMockedRepositoryWithSamples<TRepository, TModel>(IEnumerable<TModel> samples)
            where TRepository : class, IRepository<TModel>
            where TModel : DataStoreEntityBase
        {
            var repository = new Mock<TRepository>();

            // Setup for retrieving all non-archived samples from the mock repository.
            repository.Setup(repo => repo.UnderlyingDbSet(false)).Returns(samples.Where(entity => entity.Archived == false).AsQueryable);
            repository.Setup(repo => repo.Get(false)).Returns(samples.Where(entity => entity.Archived == false));

            // Setup for retrieving all samples from the mock repository.
            repository.Setup(repo => repo.UnderlyingDbSet(true)).Returns(samples.AsQueryable);
            repository.Setup(repo => repo.Get(true)).Returns(samples);

            // Setup no-op on LoadCollection.
            repository.Setup(repo => repo.LoadCollection(It.IsAny<TModel>(), It.IsAny<Expression<Func<TModel, ICollection<object>>>>()));

            // Setup for retrieving non-archived models from the mock repository.
            repository.Setup(repo => repo.Get(It.IsAny<Expression<Func<TModel, bool>>>(), false, false))
                .Returns<Expression<Func<TModel, bool>>, bool, bool>(
                    (expression, includeArchived, trackChanges) => samples
                        .Where(expression.Compile())
                        .Where(model => !model.Archived));

            // Setup for retrieving all models (including archived) from the mock repository.
            repository.Setup(repo => repo.Get(It.IsAny<Expression<Func<TModel, bool>>>(), true, false))
                .Returns<Expression<Func<TModel, bool>>, bool, bool>(
                    (expression, includeArchived, trackChanges) => samples.Where(expression.Compile()));

            repository.Setup(repo => repo.Get(It.IsAny<int>(), It.IsAny<bool>())).Returns<int, bool>((id, allowArchived) =>
                {
                    var sampleToReturn = samples
                        .FirstOrDefault(sample => sample.Id == id && (sample.Archived == false || sample.Archived == allowArchived));
                    if (sampleToReturn == null)
                    {
                        throw new EntityNotFoundException();
                    }
                    return sampleToReturn;
                });

            repository.Setup(repo => repo.Get(It.IsAny<int>())).Returns<int>(
                id =>
                {
                    var sampleToReturn = samples.FirstOrDefault(sample => sample.Id == id);
                    if (sampleToReturn == null)
                    {
                        throw new EntityNotFoundException();
                    }
                    return sampleToReturn;
                });

            // Setup for transactions from the mock repository.
            repository.Setup(repo => repo.BeginTransaction()).Returns(new Mock<ITransaction>().Object);

            return repository;
        }

        /// <summary>
        /// Gets an empty mocked repository.
        /// </summary>
        /// <typeparam name="TRepository">The type of repository to mock.</typeparam>
        /// <typeparam name="TModel">The model to use in the mock repository.</typeparam>
        /// <returns>Mocked repository containing no entities.</returns>
        public static Mock<TRepository> GetEmptyMockedRepository<TRepository, TModel>()
            where TRepository : class, IRepository<TModel>
            where TModel : DataStoreEntityBase
        {
            return GetMockedRepositoryWithSamples<TRepository, TModel>(new List<TModel>());
        }
    }
}
