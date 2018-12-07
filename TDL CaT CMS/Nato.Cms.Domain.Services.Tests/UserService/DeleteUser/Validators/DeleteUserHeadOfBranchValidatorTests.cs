using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserDocumentOriginatorValidator"/>
    /// </summary>
    [TestClass]
    public class DeleteUserHeadOfBranchValidatorTests
    {
        /// <summary>
        /// Validator to test.
        /// </summary>
        private DeleteUserHeadOfBranchValidator _validatorToTest;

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
            var service = new Mock<IBranchService>();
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

            service.Setup(s => s.GetAll(false)).Returns(branches.AsQueryable());
            _validatorToTest = new DeleteUserHeadOfBranchValidator(service.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserHeadOfBranchValidator"/> given null <see cref="IBranchService"/> it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateValidator_GivenNullBranchService_ThrowsArgumentNullException()
        {
            try
            {
                DeleteUserHeadOfBranchValidator validator = GetValidator();
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("branchService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchValidator.IsValid(User)"/> given <see cref="User"/> that is <see cref="Branch.BranchHead"/> it returns <see langword="false"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsHeadOfBranch_ReturnsFalse()
        {
            Assert.IsFalse(_validatorToTest.IsValid(_headOfBranch));
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserHeadOfBranchValidator.IsValid(User)"/> given <see cref="User"/> that is <see cref="Branch.BranchHead"/> it returns <see langword="true"/>.
        /// </summary>
        [TestMethod]
        public void IsValid_GivenUserThatIsNotHeadOfBranch_ReturnsTrue()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            Assert.IsTrue(_validatorToTest.IsValid(user));
        }

        /// <summary>
        /// Gets validator for testing.
        /// </summary>
        /// <returns>Validator for testing.</returns>
        private static DeleteUserHeadOfBranchValidator GetValidator()
        {
            return new DeleteUserHeadOfBranchValidator(null);
        }
    }
}
