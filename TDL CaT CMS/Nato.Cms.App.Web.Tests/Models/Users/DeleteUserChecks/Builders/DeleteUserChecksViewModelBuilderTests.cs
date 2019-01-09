using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserChecksViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserChecksViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Method for instantiating and returning the <see cref="DeleteUserChecksViewModelBuilder"/>.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserChecksViewModelBuilder"/>.</returns>
        private DeleteUserChecksViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserChecksViewModelBuilder();
        }
    }
}
