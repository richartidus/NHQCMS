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

            // Setup for retrieving all samples from the mock repository.
            repository.Setup(repo => repo.Get(false)).Returns(samples);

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

            // Setup for retrieving an individual model by its Id property.
            foreach (var sample in samples)
            {
                repository.Setup(repo => repo.Get(It.IsAny<int>())).Returns<int>(
                    (id) =>
                    {
                        var sampleToReturn = samples.Where(s => s.Id == id).FirstOrDefault();
                        if (sampleToReturn == null)
                        {
                            throw new EntityNotFoundException();
                        }
                        return sampleToReturn;
                    });
            }

            return repository;
        }
    }
}
