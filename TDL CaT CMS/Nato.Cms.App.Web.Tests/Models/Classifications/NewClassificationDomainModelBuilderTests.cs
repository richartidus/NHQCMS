using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Classifications;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Tests.Models.Classifications
{
    /// <summary>
    /// Unit tests for <see cref="NewClassificationDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewClassificationDomainModelBuilderTests
    {
        /// <summary>
        /// Ensures <see cref="NewClassificationDomainModelBuilder.Build"/> throws if <see cref="NewClassificationDomainModelBuilder.SetViewModel"/>
        /// has not been set.
        /// </summary>
        [TestMethod]
        public void Build_NoViewModel_Throws()
        {
            try
            {
                new NewClassificationDomainModelBuilder()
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
            var domainModel = new NewClassificationDomainModelBuilder()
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

            var domainModel = new NewClassificationDomainModelBuilder()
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
            const int initialPosition = 1;

            var validViewModel = GetValidViewModel();

            var domainModel = new NewClassificationDomainModelBuilder()
                .SetViewModel(validViewModel)
                .Build();

            Assert.AreEqual(initialPosition, domainModel.Position);
        }

        /// <summary>
        /// Gets a valid <see cref="ClassificationViewModel"/> for use in tests.
        /// </summary>
        /// <returns>Valid model.</returns>
        private static ClassificationViewModel GetValidViewModel()
        {
            return new ClassificationViewModel
            {
                Name = "NATO Unclassified"
            };
        }
    }
}
