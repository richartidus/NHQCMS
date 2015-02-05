using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Linq.Expressions;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the Request Access controller.
    /// </summary>
    [TestClass]
    public class RequestAccessController_Tests
    {
        /// <summary>
        /// Makes sure that the Index Get action returns the request access form.
        /// </summary>
        [TestMethod]
        public void RequestAccessGetIndex_Test()
        {
            var controller = GetController();

            var result = controller.Index() as ViewResult;

            Assert.AreEqual("Index", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(RequestAccessViewModel));
        }

        /// <summary>
        /// Ensures that an access request is created when a valid view model is passed to the controller.
        /// </summary>
        [TestMethod]
        public void ValidRequestAccessViewModel_Test()
        {
            var mockFacade = default(Mock<RepositoryFacade>);
            var controller = GetController(out mockFacade);

            var mockUserRepo = RepositoryFacadeMocker.MockUserSetup();
            var mockTransaction = new Mock<ITransaction>();
            mockUserRepo.Setup(repo => repo.BeginTransaction()).Returns(mockTransaction.Object);
            mockFacade.Object.UserRepository = mockUserRepo.Object;

            var result = controller.Index(GetValidModel()) as RedirectToRouteResult;

            mockUserRepo.Verify(userRepo => userRepo.Save(It.IsAny<User>()));
            mockTransaction.Verify(transaction => transaction.Commit());
            Assert.AreEqual("User", result.RouteValues["controller"]);
            Assert.AreEqual("Login", result.RouteValues["action"]);
        }

        /// <summary>
        /// Ensures that any DB changes are rolled back and that an exception is thrown should something go wrong.
        /// </summary>
        [TestMethod]
        public void ExceptionRollsBackAndThrows_Test()
        {
            var mockFacade = default(Mock<RepositoryFacade>);
            var controller = GetController(out mockFacade);

            var mockUserRepo = RepositoryFacadeMocker.MockUserSetup();
            var mockTransaction = new Mock<ITransaction>();
            mockUserRepo.Setup(repo => repo.BeginTransaction()).Returns(mockTransaction.Object);
            mockUserRepo.Setup(userRepo => userRepo.Save(It.IsAny<User>())).Throws(new Exception());
            mockFacade.Object.UserRepository = mockUserRepo.Object;

            try
            {
                controller.Index(GetValidModel());
                Assert.Fail("An exception was not thrown.");
            }
            catch
            {
                mockTransaction.Verify(transaction => transaction.Rollback());
                mockTransaction.Verify(transaction => transaction.Commit(), Times.Never);
            }
        }

        /// <summary>
        /// Ensures that the controller returns the request access form with errors if the ModelState contains a failed validation.
        /// </summary>
        [TestMethod]
        public void InvalidRequestAccessViewModel_Test()
        {
            var controller = GetController();
            controller.ModelState.AddModelError("TestError", "Test Error");
            var model = new RequestAccessViewModel();

            var result = controller.Index(model) as ViewResult;

            Assert.IsFalse(controller.ModelState.IsValid);
            Assert.AreEqual("Index", result.ViewName);
            Assert.IsInstanceOfType(result.Model, typeof(RequestAccessViewModel));
        }

        /// <summary>
        /// Makes sure that if all address lines are blank a model error is added and the form returned to the user.
        /// </summary>
        [TestMethod]
        public void MissingAddressReturnsModelError_Test()
        {
            var controller = GetController();
            var model = GetValidModel();
            model.AddressLine1 = null;
            model.AddressLine2 = "";
            model.AddressLine3 = string.Empty;
            
            var viewResult = controller.Index(model) as ViewResult;

            Assert.IsFalse(controller.ModelState.IsValid);
            Assert.IsTrue(CheckModelStateContainsErrorMessage(controller.ModelState, "At least one address line is required."));
            Assert.AreEqual("Index", viewResult.ViewName);
            Assert.IsInstanceOfType(viewResult.Model, typeof(RequestAccessViewModel));
        }

        /// <summary>
        /// Ensures that the rank id is used to get the RankTitle if a rank has been selected.
        /// </summary>
        [TestMethod]
        public void RankIdStoresInRankTitleId_Test()
        {
            var testRankId = 1;

            var mockFacade = default(Mock<RepositoryFacade>);
            var controller = GetController(out mockFacade);

            var mockRankTitleRepo = RepositoryFacadeMocker.MockRankTitleSetup();
            mockRankTitleRepo.Setup(rankTitleRepo => rankTitleRepo.Get(It.IsAny<int>())).Callback<int>(passedId =>
            {
                Assert.AreEqual(testRankId, passedId);
            });
            mockFacade.Object.NatoRankTitleRepository = mockRankTitleRepo.Object;

            var model = GetValidModel();
            model.Status = User.Statuses.Military;
            model.RankId = testRankId;
            model.TitleId = null;

            controller.Index(model);

            mockRankTitleRepo.Verify(rankTitleRepo => rankTitleRepo.Get(It.IsAny<int>()));
        }

        /// <summary>
        /// Ensures that the title id is used to get the RankTitle if a title has been selected.
        /// </summary>
        [TestMethod]
        public void TitleIdStoresInRankTitleId_Test()
        {
            var testTitleId = 1;

            var mockFacade = default(Mock<RepositoryFacade>);
            var controller = GetController(out mockFacade);

            var mockRankTitleRepo = RepositoryFacadeMocker.MockRankTitleSetup();
            mockRankTitleRepo.Setup(rankTitleRepo => rankTitleRepo.Get(It.IsAny<int>())).Callback<int>(passedId =>
            {
                Assert.AreEqual(testTitleId, passedId);
            });
            mockFacade.Object.NatoRankTitleRepository = mockRankTitleRepo.Object;

            var model = GetValidModel();
            model.RankId = null;
            model.TitleId = testTitleId;

            controller.Index(model);

            mockRankTitleRepo.Verify(rankTitleRepo => rankTitleRepo.Get(It.IsAny<int>()));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the Status field is set to Military.
        /// </summary>
        [TestMethod]
        public void StatusMilitaryRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.Military
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.RankId));
            Assert.IsTrue(CheckModelStateContainsRequiredField<string>(controller.ModelState, model => model.Organisation));
            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.GroupId));
            Assert.IsTrue(CheckModelStateContainsRequiredField<Account.Roles?>(controller.ModelState, model => model.UserType));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the Status field is set to Government.
        /// </summary>
        [TestMethod]
        public void StatusGovernmentRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.Government
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<User.SubStatuses?>(controller.ModelState, model => model.SubStatus));
            Assert.IsTrue(CheckModelStateContainsRequiredField<string>(controller.ModelState, model => model.Organisation));
            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.GroupId));
            Assert.IsTrue(CheckModelStateContainsRequiredField<Account.Roles?>(controller.ModelState, model => model.UserType));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the Status field is set to NATO.
        /// </summary>
        [TestMethod]
        public void StatusNatoRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.NATO
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<User.SubStatuses?>(controller.ModelState, model => model.SubStatus));
            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.OrganisationId));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the Status field is set to Industry.
        /// </summary>
        [TestMethod]
        public void StatusIndustryRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.Industry
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.TitleId));
            Assert.IsTrue(CheckModelStateContainsRequiredField<string>(controller.ModelState, model => model.Organisation));
            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.GroupId));
            Assert.IsTrue(CheckModelStateContainsRequiredField<Account.Roles?>(controller.ModelState, model => model.UserType));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the SubStatus field is set to Military.
        /// </summary>
        [TestMethod]
        public void SubStatusMilitaryRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.Government,
                SubStatus = User.SubStatuses.Military
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.RankId));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the SubStatus field is set to Civilian.
        /// </summary>
        [TestMethod]
        public void SubStatusCivilianRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.Government,
                SubStatus = User.SubStatuses.Civilian
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.TitleId));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the NATO Organisation field is set to NHQC3S.
        /// </summary>
        [TestMethod]
        public void NatoOrganisationNhqc3sRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.NATO,
                OrganisationId = (int)User.NatoOrganisations.NHQC3S
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.AssociatedBodyId));
        }

        /// <summary>
        /// Ensures correct fields are marked as required if the NATO Organisation field is set to a value other than NHQC3S.
        /// </summary>
        [TestMethod]
        public void NatoOrganisationOtherRequiredFields_Test()
        {
            var controller = GetController();
            var postedModel = new RequestAccessViewModel
            {
                Status = User.Statuses.NATO,
                OrganisationId = (int)User.NatoOrganisations.Other
            };

            var result = controller.Index(postedModel);

            Assert.IsTrue(CheckModelStateContainsRequiredField<int?>(controller.ModelState, model => model.GroupId));
            Assert.IsTrue(CheckModelStateContainsRequiredField<Account.Roles?>(controller.ModelState, model => model.UserType));
        }

        /// <summary>
        /// Checks to make sure the model state has a field with an error that it is required.
        /// </summary>
        /// <typeparam name="TProperty">The data type the field stores.</typeparam>
        /// <param name="fieldExpression">Expression to the field.</param>
        /// <returns>True if field has a required error on it, false otherwise.</returns>
        private bool CheckModelStateContainsRequiredField<TProperty>(ModelStateDictionary modelState,
            Expression<Func<RequestAccessViewModel, TProperty>> fieldExpression)
        {
            var containsRequiredField = false;

            var fieldModelState = modelState[GetFieldKeyName<TProperty>(fieldExpression)];

            if (fieldModelState != null)
            {
                foreach (var error in fieldModelState.Errors)
                {
                    if (error.ErrorMessage.Contains("is required."))
                    {
                        containsRequiredField = true;
                    }
                }
            }

            return containsRequiredField;
        }

        /// <summary>
        /// Gets the string used as the key for a field.
        /// </summary>
        /// <typeparam name="TProperty">The type of variable the field stores.</typeparam>
        /// <param name="expression">Expression of the field to get the key for.</param>
        /// <returns>String of the name used as the key for a field.</returns>
        private string GetFieldKeyName<TProperty>(Expression<Func<RequestAccessViewModel, TProperty>> expression)
        {
            return ExpressionHelper.GetExpressionText(expression);
        }

        /// <summary>
        /// Gets a mocked user repository with a mocked transaction in it.
        /// </summary>
        /// <returns></returns>
        private Mock<IUserRepository> GetMockUserRepoWithMockTransaction()
        {
            var mockUserRepo = RepositoryFacadeMocker.MockUserSetup();

            var mockTransaction = new Mock<ITransaction>();
            mockUserRepo.Setup(repo => repo.BeginTransaction()).Returns(mockTransaction.Object);

            return mockUserRepo;
        }

        /// <summary>
        /// Checks to see if the passed error message exists in the passed model state.
        /// </summary>
        /// <param name="modelState">The model state to search for the error message in.</param>
        /// <param name="errorMessage">The error message to search for.</param>
        /// <returns>True if the model state contains the error, false otherwise.</returns>
        private bool CheckModelStateContainsErrorMessage(ModelStateDictionary modelState, string errorMessage)
        {
            foreach (var modelStateValue in modelState.Values)
            {
                foreach (var modelError in modelStateValue.Errors)
                {
                    if (modelError.ErrorMessage == errorMessage)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Checks to see if the passed key exists in the passed model state.
        /// </summary>
        /// <param name="modelState">The model state to search in.</param>
        /// <param name="key">The key to look for in the model state.</param>
        /// <returns>True if the key is in the model state, false otherwise.</returns>
        private bool CheckModelStateContainsErrorKey(ModelStateDictionary modelState, string key)
        {
            return modelState.Keys.Contains(key);
        }

        /// <summary>
        /// Gets a valid RequestAccessViewModel for use in tests.
        /// </summary>
        /// <returns>RequestAccessViewModel with valid data.</returns>
        private RequestAccessViewModel GetValidModel()
        {
            var model = new RequestAccessViewModel
            {
                Status = User.Statuses.Industry,
                TitleId = 1,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = 1,
                Organisation = "borwell Ltd.",
                GroupId = 1,
                UserType = Account.Roles.User,
                Position = "Software Engineer",
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                AddressLine3 = "Geraldine Road",
                City = "Malvern",
                ZipCode = "WR14 3SZ",
                CountryId = 1
            };

            return model;
        }

        /// <summary>
        /// Gets a request access controller with mocked services to use during testing.
        /// </summary>
        /// <param name="mockFacade">RepositoryFacade used to construct controller. Can be used later to configure moq (setup, callback etc.).</param>
        /// <returns>RequestAccessController with mocked facades and services.</returns>
        private RequestAccessController GetController(out Mock<RepositoryFacade> mockFacade)
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();
            mockFacade = RepositoryFacadeMocker.MockFacade();
            mockFacade.Object.UserRepository = GetMockUserRepoWithMockTransaction().Object;

            var controller = new RequestAccessController(mockFacade.Object, mockMembershipService.Object, mockProfileService.Object);

            return controller;
        }

        /// <summary>
        /// Gets a request access controller with mocked services to use during testing.
        /// </summary>
        /// <returns>RequestAccessController constructed with basic mocked facades and services.</returns>
        private RequestAccessController GetController()
        {
            var mockFacade = default(Mock<RepositoryFacade>);
            return GetController(out mockFacade);
        }
    }
}
