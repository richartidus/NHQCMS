using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserCollaborationOriginatorViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserCollaborationOriginatorViewModelBuilderTests
    {
        /// <summary>
        /// The builder to test.
        /// </summary>
        private DeleteUserCollaborationOriginatorViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _builderToTest = new DeleteUserCollaborationOriginatorViewModelBuilder();
        }

        /// <summary>
        /// Ensures that when calling <see cref="IDeleteUserViewModelBuilder.Build()"/> without setting the <see cref="IDeleteUserRequest"/> it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_domainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="IDeleteUserViewModelBuilder.Build()"/> given a <see cref="IDeleteUserRequest"/> it builds the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenDomainModel_BuildsViewModel()
        {
            var domainModel = DeleteUserModels.GetCollaborationtOriginatorRequest(false);
            var viewModel = _builderToTest
                .SetDomainModel(domainModel)
                .Build();

            Assert.AreEqual(domainModel.UserId, viewModel.UserId);
            Assert.AreEqual(domainModel.RequestType, viewModel.RequestType);
        }
    }
}