using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Classifications;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Classifications
{
    /// <summary>
    /// Unit tests for <see cref="NewClassificationDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewClassificationDomainModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewClassificationDomainModelBuilder"/> throws if a null <see cref="ClassificationService"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullService_Throws()
        {
            try
            {
                new NewClassificationDomainModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException argumentNullException)
            {
                Assert.AreEqual("classificationService", argumentNullException.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="NewClassificationDomainModelBuilder.Build"/> throws if <see cref="NewClassificationDomainModelBuilder.SetViewModel"/>
        /// has not been set.
        /// </summary>
        [TestMethod]
        public void Build_NoViewModel_Throws()
        {
            try
            {
                new NewClassificationDomainModelBuilder(GetMockClassificationService())
                    .Build();

                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException builderException)
            {
                Assert.AreEqual(nameof(NewClassificationDomainModelBuilder.SetViewModel), builderException.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="NewClassificationDomainModelBuilder.Build"/> doesn't set <see cref="DataStoreEntityBase.Id"/>.
        /// </summary>
        /// <remarks>Id should be left at the default value so the database sets an auto-incremented Id when saving.</remarks>
        [TestMethod]
        public void Build_Valid_DefaultId()
        {
            var domainModel = new NewClassificationDomainModelBuilder(GetMockClassificationService())
                .SetViewModel(GetValidViewModel())
                .Build();

            Assert.AreEqual(default(int), domainModel.Id);
        }

        /// <summary>
        /// Ensures <see cref="NewClassificationDomainModelBuilder.Build"/> sets <see cref="Classification.Name"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsName()
        {
            var validViewModel = GetValidViewModel();

            var domainModel = new NewClassificationDomainModelBuilder(GetMockClassificationService())
                .SetViewModel(validViewModel)
                .Build();

            Assert.AreEqual(validViewModel.Name, domainModel.Name);
        }

        /// <summary>
        /// Ensures <see cref="NewClassificationDomainModelBuilder.Build"/> sets <see cref="Classification.Position"/>
        /// when there are no other <see cref="Classification"/> entities in the data store.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsInitialPosition()
        {
            // Position for the first created Classification.
            const int initialPosition = 1;

            var validViewModel = GetValidViewModel();

            var domainModel = new NewClassificationDomainModelBuilder(GetMockClassificationService())
                .SetViewModel(validViewModel)
                .Build();

            Assert.AreEqual(initialPosition, domainModel.Position);
        }

        /// <summary>
        /// Ensures <see cref="NewClassificationDomainModelBuilder.Build"/> sets <see cref="Classification.Position"/>
        /// to the next highest value (1 higher than the current highest <see cref="Classification"/>).
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsNextPosition()
        {
            var existingClassifications = new[]
            {
                GetValidClassificationWithPosition(1),
                GetValidClassificationWithPosition(2),
                GetValidClassificationWithPosition(3)
            };

            // Create service with existing classifications.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork
                .Setup(unitOfWork => unitOfWork.GetRepository<Classification>())
                .Returns(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(existingClassifications).Object);
            var classificationService = new ClassificationService(mockUnitOfWork.Object);

            var domainModel = new NewClassificationDomainModelBuilder(classificationService)
                .SetViewModel(GetValidViewModel())
                .Build();

            Assert.AreEqual(
                existingClassifications.Max(classification => classification.Position) + 1,
                domainModel.Position);
        }

        /// <summary>
        /// Ensures <see cref="NewClassificationDomainModelBuilder.Build"/> sets <see cref="Classification.Position"/>
        /// to the next highest value (1 higher than the current highest <see cref="Classification"/>, including archived).
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsNextPositionIncludingArchived()
        {
            // Create an archived entity with a high position.
            var archivedClassification = GetValidClassificationWithPosition(9999);
            archivedClassification.Archived = true;

            // Create service with existing archived classification.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork
                .Setup(unitOfWork => unitOfWork.GetRepository<Classification>())
                .Returns(RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Classification>, Classification>(new[] { archivedClassification }).Object);
            var classificationService = new ClassificationService(mockUnitOfWork.Object);

            var domainModel = new NewClassificationDomainModelBuilder(classificationService)
                .SetViewModel(GetValidViewModel())
                .Build();

            Assert.AreEqual(archivedClassification.Position + 1, domainModel.Position);
        }

        /// <summary>
        /// Gets a mock <see cref="ClassificationService"/>.
        /// </summary>
        /// <returns>Mocked service.</returns>
        private static ClassificationService GetMockClassificationService()
        {
            return new ClassificationService(UnitOfWorkMocker.MockUnitOfWork().Object);
        }

        /// <summary>
        /// Gets a valid <see cref="NewClassificationViewModel"/> for use in tests.
        /// </summary>
        /// <returns>Valid model.</returns>
        private static NewClassificationViewModel GetValidViewModel()
        {
            return new NewClassificationViewModel
            {
                Name = "NATO Unclassified"
            };
        }

        /// <summary>
        /// Gets a valid <see cref="Classification"/> with the provided position.
        /// </summary>
        /// <param name="position">Position to use.</param>
        /// <returns><see cref="Classification"/> with provided position.</returns>
        private static Classification GetValidClassificationWithPosition(int position)
        {
            var classification = ClassificationModels.GetValidClassification();
            classification.Position = position;

            return classification;
        }
    }
}
