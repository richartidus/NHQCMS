using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Tests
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

            repository.Setup(repo => repo.Get(false)).Returns(samples);
            repository.Setup(repo => repo.Get(It.IsAny<Expression<Func<TModel, bool>>>(), false, false))
                .Returns<Expression<Func<TModel, bool>>, bool, bool>(
                    (expression, includeArchived, trackChanges) => samples.Where(expression.Compile()));

            repository.Setup(repo => repo.Get(It.IsAny<Expression<Func<TModel, bool>>>(), true, false))
                .Returns<Expression<Func<TModel, bool>>, bool, bool>(
                    (expression, includeArchived, trackChanges) => samples.Where(expression.Compile()));

            foreach (var sample in samples)
            {
                repository.Setup(repo => repo.Get(sample.Id)).Returns(sample);
            }

            return repository;
        }
    }
}
