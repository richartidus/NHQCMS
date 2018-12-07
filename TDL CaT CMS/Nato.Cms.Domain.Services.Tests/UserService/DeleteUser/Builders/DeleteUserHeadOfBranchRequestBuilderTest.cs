using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserHeadOfBranchRequestBuilder"/>
    /// </summary>
    [TestClass]
    public class DeleteUserHeadOfBranchRequestBuilderTest
    {
        /// <summary>
        /// The <see cref="DeleteUserHeadOfBranchRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserHeadOfBranchRequestBuilder _builderToTest;


        /// <summary>
        /// A mock <see cref="IBranchService"/> to use in tests.
        /// </summary>
        private Mock<IBranchService> _mockBranchService;

        /// <summary>
        /// The <see cref="Branch.BranchHead"/> of all the <see cref="Branch"/>(s) for use in tests.
        /// </summary>
        private User _headOfBranch;

        /// <summary>
        /// Initialises the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _headOfBranch = UserModels.GetValidUserWithAccount(2);
            _mockBranchService = new Mock<IBranchService>();
            var branches = new List<Branch>();
            for (int i = 0; i < 3; i++)
            {
                var branch = new Branch()
                {
                    Name = "TestBranch" + i,
                    BranchHead = _headOfBranch
                };
                branches.Add(branch);
            }

            _mockBranchService.Setup(s => s.GetAll(true)).Returns(branches.AsQueryable());
            _builderToTest = new DeleteUserHeadOfBranchRequestBuilder(_mockBranchService.Object);
        }

        /// <summary>
        /// Ensures that when intantiating the <see cref="DeleteUserHeadOfBranchRequestBuilder"/> and giving it null <see cref="IBranchService"/> it throws as <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIbranchService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserHeadOfBranchRequestBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual(ex.ParamName, "branchService");
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchRequestBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var request = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchRequestBuilder.Build"/> given a <see cref="User"/> who is a <see cref="Branch.BranchHead"/>, it returns an invalid <see cref="DeleteUserDocumentOriginatorRequestBuilder"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsHeadOfBranch_ReturnsInvalidRequestObject()
        {
            var request = _builderToTest
                .SetUser(_headOfBranch)
                .Build();
            Assert.IsFalse(request.IsValid);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchRequestBuilder.Build"/> given a <see cref="User"/> who is a not a <see cref="Branch.BranchHead"/>, it returns a valid <see cref="DeleteUserDocumentOriginatorRequestBuilder"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserThatIsNoTHeadOfBranch_ReturnsvalidRequestObject()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var request = _builderToTest
                .SetUser(user)
                .Build();
            Assert.IsTrue(request.IsValid);
        }
    }
}
