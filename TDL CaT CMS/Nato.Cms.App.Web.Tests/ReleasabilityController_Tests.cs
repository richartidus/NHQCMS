using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for <see cref="ReleasabilityController"/>
    /// </summary>
    [TestClass]
    public class ReleasabilityController_Tests
    {
        /// <summary>
        /// Ensure the correct view is loaded for Index
        /// </summary>
        [TestMethod]
        public void IndexActionReturnsIndexView_Test()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            mockContext.RegisterMockRepository(new Mock<GenericRepository<Releasability>>().Object);
            var controller = new ReleasabilityController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var view = controller.Index() as ViewResult;

            Assert.AreEqual("Index", view.ViewName);
        }

        /// <summary>
        /// Ensure the correct view is loaded for New
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            var mockContext = UnitOfWorkMocker.MockUnitOfWork();
            mockContext.RegisterMockRepository(UnitOfWorkMocker.MockUserSetup().Object);

            var mockCommunities = new List<Community> { new Community("North Atlantic Treaty Organisation", "NATO", 1) };
            var mockCommunityRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Community>, Community>(
                    mockCommunities);
            mockContext.RegisterMockRepository(mockCommunityRepo.Object);

            var mockNation = new Nation("United Kingdom", 1) { Communities = mockCommunities };
            var mockNations = new List<Nation> { mockNation };
            var mockNationsRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Nation>, Nation>(mockNations);
            mockContext.RegisterMockRepository(mockNationsRepo.Object);

            var controller = new ReleasabilityController(
                MockObject.Get<ILogger>(),
                mockContext.Object,
                UnitOfWorkMocker.MockMembershipService().Object,
                MockObject.Get<IProfileService>());
            var view = controller.New() as ViewResult;

            Assert.AreEqual("New", view.ViewName);
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void NewActionModelSaving_Test()
        {
            var testViewModels = new[]
            {
                new ReleasabilityViewModel() { Name = "EAPC" },
                new ReleasabilityViewModel() { Name = "PfP" }
            };

            var mockReleasabilityContext = new Mock<GenericRepository<Releasability>>();
            var mockNationContext = new Mock<GenericRepository<Nation>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = new Releasability("TemporaryName"); // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Releasability object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            mockNationContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => { return new Nation("test", id); });

            mockFacade.RegisterMockRepository(mockNationContext.Object);
            mockFacade.RegisterMockRepository(mockReleasabilityContext.Object);

            var controller = new ReleasabilityController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            foreach (var model in testViewModels)
            {
                controller.New(model);

                Assert.AreEqual(default(int), passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);
            }
        }

        /// <summary>
        /// Tests to make sure communities are correctly saved in the model
        /// </summary>
        [TestMethod]
        public void NewActionModelCommunitiesSaving_Test()
        {
            var testViewModels = new[]
            {
                new ReleasabilityViewModel()
                {
                    Name = "EAPC",
                    Members =
                    {
                        CommunitiesList = new List<CheckableListTableViewModel>()
                        {
                            new CheckableListTableViewModel() { Id = 1, Label = "EAPC", Checked = true },
                            new CheckableListTableViewModel() { Id = 2, Label = "Full NATO" }
                        }
                    }
                },
                new ReleasabilityViewModel()
                {
                    Name = "PfP",
                    Members =
                    {
                        CommunitiesList = new List<CheckableListTableViewModel>()
                        {
                            new CheckableListTableViewModel() { Id = 1, Label = "PfP" },
                            new CheckableListTableViewModel() { Id = 2, Label = "Full NATO", Checked = true }
                        }
                    }
                }
            };

            var mockReleasabilityContext = new Mock<GenericRepository<Releasability>>();
            var mockCommunityContext = new Mock<GenericRepository<Community>>();

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = new Releasability("TemporaryName"); // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Releasability object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            mockCommunityContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Community("test", "test", id));

            mockFacade.RegisterMockRepository(mockCommunityContext.Object);
            mockFacade.RegisterMockRepository(mockReleasabilityContext.Object);
            var controller = new ReleasabilityController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            foreach (var model in testViewModels)
            {
                controller.New(model);

                AssertIfCommunityExists(passedObject, model);
            }
        }

        /// <summary>
        /// Tests to make sure nations are correctly saved in the model
        /// </summary>
        [TestMethod]
        public void NewActionModelNationsSaving_Test()
        {
            var testViewModels = new[]
            {
                new ReleasabilityViewModel()
                {
                    Name = "EAPC",
                    Members =
                    {
                        NationsList = new List<LinkedCheckableListTableViewModel>()
                        {
                            new LinkedCheckableListTableViewModel() { Id = 1, Label = "United Kingdom", LinkedIds = new int[] { 2 } },
                            new LinkedCheckableListTableViewModel()
                            {
                                Id = 2,
                                Label = "Belgium",
                                LinkedIds = new int[] { 1 },
                                Checked = true
                            }
                        }
                    }
                },
                new ReleasabilityViewModel()
                {
                    Name = "PfP",
                    Members =
                    {
                        NationsList = new List<LinkedCheckableListTableViewModel>()
                        {
                            new LinkedCheckableListTableViewModel()
                            {
                                Id = 1,
                                Label = "United Kingdom",
                                LinkedIds = new int[] { 2 },
                                Checked = true
                            },
                            new LinkedCheckableListTableViewModel() { Id = 2, Label = "Belgium", LinkedIds = new int[] { 1 } }
                        }
                    }
                }
            };

            var mockReleasabilityContext = new Mock<GenericRepository<Releasability>>();
            var mockNationContext = new Mock<GenericRepository<Nation>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = new Releasability("TemporaryName"); // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Releasability object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            mockNationContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Nation("test", id));
            mockFacade.RegisterMockRepository(mockNationContext.Object);
            mockFacade.RegisterMockRepository(mockReleasabilityContext.Object);
            var controller = new ReleasabilityController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            foreach (var model in testViewModels)
            {
                controller.New(model);

                AssertIfNationExists(passedObject, model);
            }
        }

        /// <summary>
        /// Makes sure that the model that gets saved is the same as the one passed to the action
        /// </summary>
        [TestMethod]
        public void UpdateActionModelSaving_Test()
        {
            var testViewModels = new[]
            {
                new ReleasabilityViewModel()
                {
                    Id = 1,
                    Name = "EAPC",
                    Members =
                    {
                        CommunitiesList = new List<CheckableListTableViewModel>()
                        {
                            new CheckableListTableViewModel() { Id = 1, Label = "PfP" },
                            new CheckableListTableViewModel() { Id = 2, Label = "Full NATO", Checked = true }
                        },
                        NationsList = new List<LinkedCheckableListTableViewModel>()
                        {
                            new LinkedCheckableListTableViewModel()
                            {
                                Id = 1,
                                Label = "United Kingdom",
                                LinkedIds = new int[] { 2 },
                                Checked = true
                            },
                            new LinkedCheckableListTableViewModel() { Id = 2, Label = "Belgium", LinkedIds = new int[] { 1 } }
                        }
                    }
                },
                new ReleasabilityViewModel()
                {
                    Id = 2,
                    Name = "PfP",
                    Members =
                    {
                        CommunitiesList = new List<CheckableListTableViewModel>()
                        {
                            new CheckableListTableViewModel() { Id = 1, Label = "PfP", Checked = true },
                            new CheckableListTableViewModel() { Id = 2, Label = "Full NATO", Checked = true }
                        },
                        NationsList = new List<LinkedCheckableListTableViewModel>()
                        {
                            new LinkedCheckableListTableViewModel()
                            {
                                Id = 1,
                                Label = "United Kingdom",
                                LinkedIds = new int[] { 2 },
                                Checked = true
                            },
                            new LinkedCheckableListTableViewModel()
                            {
                                Id = 2,
                                Label = "Belgium",
                                LinkedIds = new int[] { 1 },
                                Checked = true
                            }
                        }
                    }
                },
            };

            var mockReleasabilityContext = new Mock<GenericRepository<Releasability>>();
            var mockCommunityContext = new Mock<GenericRepository<Community>>();
            var mockNationContext = new Mock<GenericRepository<Nation>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var passedObject = new Releasability("TemporaryName"); // Will hold the object passed to repository.Save()

            // When m_repository.Save is called using a Releasability object, run the callback.
            // Callback captures parameter passed to m_repository.Save and stores it in local variable.
            mockReleasabilityContext.Setup(repository => repository.Save(It.IsAny<Releasability>()))
                .Callback<Releasability>(passedToMethod => passedObject = passedToMethod);

            // Mock a object on repository Get() calls
            mockReleasabilityContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Releasability("test", id));
            mockCommunityContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Community("test", "test", id));
            mockNationContext.Setup(repository => repository.Get(It.IsAny<int>()))
                .Returns((int id) => new Nation("test", id));
            mockFacade.RegisterMockRepository(mockNationContext.Object);
            mockFacade.RegisterMockRepository(mockReleasabilityContext.Object);
            mockFacade.RegisterMockRepository(mockCommunityContext.Object);
            var controller = new ReleasabilityController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            foreach (var model in testViewModels)
            {
                controller.Update(model);

                Assert.AreEqual(model.Id, passedObject.Id);
                Assert.AreEqual(model.Name, passedObject.Name);

                AssertIfCommunityExists(passedObject, model);
                AssertIfNationExists(passedObject, model);
            }
        }

        /// <summary>
        /// Asserts if a community exists or doesn't exist in a passed object, depending on whether or not it was checked in the model
        /// </summary>
        /// <param name="passedObject">The object to be checked</param>
        /// <param name="model">The model used to determine if the community was selected or not</param>
        private static void AssertIfCommunityExists(Releasability passedObject, ReleasabilityViewModel model)
        {
            foreach (var community in model.Members.CommunitiesList)
            {
                var exists = false;

                foreach (var passedCommunity in passedObject.Communities)
                {
                    if (passedCommunity.Id == community.Id)
                    {
                        exists = true;
                    }
                }

                if (community.Checked)
                {
                    Assert.IsTrue(exists);
                }
                else
                {
                    Assert.IsFalse(exists);
                }
            }
        }

        /// <summary>
        /// Asserts if a nation exists or doesn't exist in a passed object, depending on whether or not it was checked in the model
        /// </summary>
        /// <param name="passedObject">The object to be checked</param>
        /// <param name="model">The model used to determine if the nation was selected or not</param>
        private static void AssertIfNationExists(Releasability passedObject, ReleasabilityViewModel model)
        {
            foreach (var nation in model.Members.NationsList)
            {
                var exists = false;

                foreach (var passedNation in passedObject.Nations)
                {
                    if (passedNation.Id == nation.Id)
                    {
                        exists = true;
                    }
                }

                if (nation.Checked)
                {
                    Assert.IsTrue(exists);
                }
                else
                {
                    Assert.IsFalse(exists);
                }
            }
        }
    }
}
