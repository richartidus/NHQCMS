//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;
//using System.Web.Routing;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using Nato.Cms.App.Web.Controllers;
//using Nato.Cms.App.Web.Models;
//using Nato.Cms.Data.Repositories;
//using Nato.Cms.Models.Domain;

//namespace Nato.Cms.App.Web.Tests
//{
//    [TestClass]
//    public class DocumentGenerationController_Tests
//    {
//        #region TestVariables
//        /// <summary>
//        /// Number of times the sample document types save method was called during the test
//        /// </summary>
//        private int SampleRepoSaveCallCount { get; set; }
//        private int ChangeProposalSavecount { get; set; }
//        private int MovementHistorySaveCount { get; set; }
//        private int RevisionHistorySaveCount { get; set; }

//        private Group SampleGroup { get; set; }
//        private Nation SampleNation { get; set; }

//        private IGroupRepository SampleGroupRepository { get; set; }
//        private IMeetingRepository SampleMeetingRepository { get; set; }
//        private IConfigurationItemRepository SampleItemRepository { get; set; }
//        private IDocumentFileRepository SampleFileRepository { get; set; }
//        private IDocumentTypeRepository SampleDocumentTypeRepository { get; set; }
//        private IClassificationRepository SampleClassificationRepository { get; set; }
//        private IReleasabilityRepository SampleReleasabilityRepository { get; set; }
//        private IDocumentNumberComponentOrderingRepository SampleDncoRepository { get; set; }
//        private IUserRepository SampleUserRepository { get; set; }
//        private IChangeProposalRepository SampleChangeProposalRepository { get; set; }
//        private IMovementRepository SampleMovementRepository { get; set; }
//        private IMovementHistoryRepository SampleMovementHistoryRepository { get; set; }
//        private IRevisionHistoryRepository SampleRevisionHistoryRepository { get; set; }
//        #endregion

//        #region Initialisers

//        private void PrepareSampleDocumentTypeRepository()
//        {
//            SampleRepoSaveCallCount = 0;
//            List<DocumentType> docType = new List<DocumentType>
//                {
//                    new DocumentType(
//                        new List<string>{"Group","Relevancy","Number","ConfigurationItem","Nation","Meeting","Revision"}, "ChangeProposal", "Change Proposal", "CP",1
//                        ),
//                    new DocumentType(
//                            new List<string>{"Group","-","Relevancy","-","Number","-","ConfigurationItem","-","Nation","-","Meeting","-","Revision"}, "WorkingPaper","Working Paper","WP",1
//                            ),
//                };

//            var mockdoctype = new Mock<IDocumentTypeRepository>();
//            mockdoctype.Setup(r => r.Save(It.IsAny<DocumentType>()))
//                .Callback<DocumentType>(m => SampleRepoSaveCallCount++);
//            mockdoctype.Setup(r => r.Get()).Returns(docType);

//            mockdoctype.Setup(r => r.Get(1)).Returns(docType[0]);
//            mockdoctype.Setup(r => r.Get(2)).Returns(docType[1]);

//            SampleDocumentTypeRepository = mockdoctype.Object;
//        }

//        private void PrepareSampleDocumentComponentOrderingRepository()
//        {
//            SampleRepoSaveCallCount = 0;

//            List<DocumentNumberComponentOrdering> dncoList = new List<DocumentNumberComponentOrdering>
//            {
//                new DocumentNumberComponentOrdering(new List<string>{"Group","-","Relevancy","-","Number","-","ConfigurationItem","-","Nation","-","Meeting","-","Revision"},1),
//                new DocumentNumberComponentOrdering(new List<string> { "[Title]", "[DocNumber]", "[ConfigItem]", "[Revisions]", "[GroupId]" },2)
//            };

//            var mockDnco = new Mock<IDocumentNumberComponentOrderingRepository>();
//            mockDnco.Setup(r => r.Save(It.IsAny<DocumentNumberComponentOrdering>()))
//                .Callback<DocumentNumberComponentOrdering>(m => SampleRepoSaveCallCount++);
//            mockDnco.Setup(r => r.Get()).Returns(dncoList);

//            SampleDncoRepository = mockDnco.Object;
//        }

//        private void PrepareGroupRepository()
//        {
//            var groupRepository = new Mock<IGroupRepository>();

//            groupRepository.Setup(r => r.Get(SampleGroup.Id))
//                .Returns(SampleGroup);

//            SampleGroupRepository = groupRepository.Object;
//        }

//        /// <summary>
//        /// Prepares the sample meeting repository 
//        /// </summary>
//        private void PrepareMeetingRepository()
//        {
//            SampleRepoSaveCallCount = 0;

//            var meetings = new List<Meeting>
//            {
//                new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), SampleGroup, 1)
//                {
//                    Host = SampleNation
//                },
//                new Meeting(2, DateTime.Parse("06/02/2012"), DateTime.Parse("09/02/2012"), SampleGroup, 2)
//                {
//                    Host = SampleNation
//                },
//                new Meeting(3, DateTime.Parse("11/06/2012"), DateTime.Parse("15/06/2012"), SampleGroup, 3)
//                {
//                    Host = SampleNation
//                },
//                new Meeting(4, DateTime.Parse("05/11/2012"), DateTime.Parse("09/11/2012"), SampleGroup, 4)
//                {
//                    Host = SampleNation
//                },
//                new Meeting(5, DateTime.Parse("18/02/2013"), DateTime.Parse("21/02/2013"), SampleGroup, 5)
//                {
//                    Host = SampleNation
//                },
//                new Meeting(6, DateTime.Parse("03/06/2013"), DateTime.Parse("07/06/2013"), SampleGroup, 6)
//                {
//                    Host = SampleNation
//                },
//                new Meeting(7, DateTime.Parse("28/10/2014"), DateTime.Parse("31/10/2014"), SampleGroup, 7)
//                {
//                    Host = SampleNation
//                },
//            };

//            var mockMeeting = new Mock<IMeetingRepository>();
//            mockMeeting.Setup(r => r.Save(It.IsAny<Meeting>()))
//                .Callback<Meeting>(m => SampleRepoSaveCallCount++);
//            mockMeeting.Setup(r => r.Get())
//                .Returns(
//                   meetings
//                );

//            mockMeeting.Setup(r => r.Get(SampleGroup))
//                .Returns(meetings);

//            SampleMeetingRepository = mockMeeting.Object;

//        }

//        private void PrepareSampleClassificationRepository()
//        {
//            SampleRepoSaveCallCount = 0;
//            List<Classification> classifications = new List<Classification>
//            {
//                new Classification("Unclassified", true),
//                new Classification("Classified", false)
//            };

//            var mockClassificationRepo = new Mock<IClassificationRepository>();
//            mockClassificationRepo.Setup(r => r.Save(It.IsAny<Classification>()))
//                .Callback<Classification>(m => SampleRepoSaveCallCount++);

//            mockClassificationRepo.Setup(r => r.Get()).Returns(classifications);

//            SampleClassificationRepository = mockClassificationRepo.Object;
//        }

//        private void PrepareSampleReleasabilityRepository()
//        {
//            SampleRepoSaveCallCount = 0;

//            List<Releasability> releasabilities = new List<Releasability>
//            {
//                new Releasability("Nato", 1),
//                new Releasability("EAPC", 2)
//            };

//            var mockReleasabilityRepo = new Mock<IReleasabilityRepository>();
//            mockReleasabilityRepo.Setup(r => r.Save(It.IsAny<Releasability>()))
//                .Callback<Releasability>(m => SampleRepoSaveCallCount++);
//            mockReleasabilityRepo.Setup(r => r.Get()).Returns(releasabilities);

//            SampleReleasabilityRepository = mockReleasabilityRepo.Object;
//        }

//        private void PrepareSampleItemRepository()
//        {
//            SampleRepoSaveCallCount = 0;

//            List<ConfigurationItem> items = new List<ConfigurationItem>
//            {
//                new ConfigurationItem("STANAG 5501", "P5501", SampleNation),
//                new ConfigurationItem("STANAG 5511", "P5511", SampleNation)
//            };

//            var mockSampleItemRepo = new Mock<IConfigurationItemRepository>();
//            mockSampleItemRepo.Setup(r => r.Save(It.IsAny<ConfigurationItem>()))
//                .Callback<ConfigurationItem>(m => SampleRepoSaveCallCount++);
//            mockSampleItemRepo.Setup(r => r.Get()).Returns(items);

//            SampleItemRepository = mockSampleItemRepo.Object;
//        }

//        private void PrepareSampleFileRepository()
//        {
//            SampleRepoSaveCallCount = 0;

//            List<DocumentFile> files = new List<DocumentFile>
//            {
//                new DocumentFile(1,1,1,1,1)
//            };

//            var mockDocFilesRepo = new Mock<IDocumentFileRepository>();
//            mockDocFilesRepo.Setup(r => r.Save(It.IsAny<DocumentFile>()))
//                .Callback<DocumentFile>(m => SampleRepoSaveCallCount++);
//            mockDocFilesRepo.Setup(r => r.Get()).Returns(files);

//            SampleFileRepository = mockDocFilesRepo.Object;
//        }

//        private void PrepareSampleChangeProposalRepository()
//        {
//            ChangeProposalSavecount = 0;

//            List<ChangeProposal> changes = new List<ChangeProposal>
//            {
//                new ChangeProposal(1,1)
//            };

//            var mockChangeProposalRepo = new Mock<IChangeProposalRepository>();
//            mockChangeProposalRepo.Setup(r => r.Save(It.IsAny<ChangeProposal>()))
//                .Callback<ChangeProposal>(m => ChangeProposalSavecount++);
//            mockChangeProposalRepo.Setup(r => r.Get()).Returns(changes);

//            SampleChangeProposalRepository = mockChangeProposalRepo.Object;
//        }

//        private void PrepareSampleMovementsRepository()
//        {
//            SampleRepoSaveCallCount = 0;

//            List<Movement> movements = new List<Movement>
//            {
//                new Movement("B",1)
//            };

//            var mockMeetingRepo = new Mock<IMovementRepository>();
//            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Movement>()))
//                .Callback<Movement>(m => SampleRepoSaveCallCount++);
//            mockMeetingRepo.Setup(r => r.Get()).Returns(movements);

//            SampleMovementRepository = mockMeetingRepo.Object;
//        }

//        private void PrepareSampleMovementsHistoryRepository()
//        {
//            MovementHistorySaveCount = 0;

//            List<MovementHistory> movements = new List<MovementHistory>
//            {
//                new MovementHistory(1,1,1)
//            };

//            var mockMeetingRepo = new Mock<IMovementHistoryRepository>();
//            mockMeetingRepo.Setup(r => r.Save(It.IsAny<MovementHistory>()))
//                .Callback<MovementHistory>(m => MovementHistorySaveCount++);
//            mockMeetingRepo.Setup(r => r.Get()).Returns(movements);

//            SampleMovementHistoryRepository = mockMeetingRepo.Object;
//        }

//        private void PrepareSampleRevisionHistoryRepository()
//        {
//            List<RevisionHistory> revisions = new List<RevisionHistory>
//            {
//                new RevisionHistory(1,1,0,1)
//            };

//            var mockRevisionRepo = new Mock<IRevisionHistoryRepository>();
//            mockRevisionRepo.Setup(r => r.Save(It.IsAny<RevisionHistory>()))
//                .Callback<RevisionHistory>(m => RevisionHistorySaveCount++);
//            mockRevisionRepo.Setup(r => r.Get()).Returns(revisions);

//            SampleRevisionHistoryRepository = mockRevisionRepo.Object;
//        }

//        private ControllerContext MockSessionContext()
//        {
//            Dictionary<string, string> docRelevancies = new Dictionary<string, string>();
//            List<string> documentRelevancies = Enum.GetNames(typeof(DocumentRelevancy)).ToList();
//            documentRelevancies.ForEach(r => docRelevancies.Add(r, DocumentRelevancyAbbreviations
//                .GetDocumentRelevancyAbbreviations((DocumentRelevancy)Enum.Parse(typeof(DocumentRelevancy), r))));
//            List<Classification> classifications = SampleClassificationRepository.Get().Select(c => c).ToList();
//            List<Releasability> releasabilities = SampleReleasabilityRepository.Get().Select(r => r).ToList();
//            DocumentGenerationViewModel docGenerator = new DocumentGenerationViewModel
//            {
//                Group = SampleGroup,
//                DocType = SampleDocumentTypeRepository.Get(1),
//                Items = SampleItemRepository.Get().ToList(),
//                Meeting = SampleMeetingRepository.Get(SampleGroup).First(),
//                Dnco = SampleDncoRepository.Get().Where(x => x.DocTypeId == 1).Select(x => x.OrderList).First(),
//                Item = SampleItemRepository.Get().First(),
//                DocRelevancies = docRelevancies,
//                DocRelevancy = docRelevancies.First().Value,
//                Document = new DocumentFile(1, 0, 0, 1, 0) { RevisionNumber = 0 },
//                Classifications = classifications,
//                Classification = classifications.First(),
//                Releasability = releasabilities.First(),
//                Releasabilities = releasabilities,
//                Nation = "GBR"
//            };

//            var mockHttpContext = new Mock<HttpContextBase>();

//            mockHttpContext.SetupSet(x => x.Session[It.IsAny<string>()] = It.IsAny<DocumentGenerationViewModel>())
//                .Callback((string name, object value) =>
//                {
//                    docGenerator = (DocumentGenerationViewModel)value;
//                    mockHttpContext.SetupGet(x => x.Session[name]).Returns(docGenerator);
//                }
//                );

//            mockHttpContext.Setup(c => c.Session["model"]).Returns(docGenerator);
//            mockHttpContext.Setup(c => c.Session["user"]).Returns("1");

//            ControllerContext controllerContext = new ControllerContext(mockHttpContext.Object, new RouteData(), new Mock<ControllerBase>().Object);
            
//            return controllerContext;
//        }

//        private void PrepareUserRepository()
//        {
//            SampleRepoSaveCallCount = 0;

//            List<User> users = new List<User>
//            {
//                new User(1)
//                {
//                    FirstName = "Jack",
//                    LastName = "Madderson",
//                    Email = "jack.madderson@borwell.com",
//                    AdditionalAddressInfo = "s",
//                    AdditionalEmail = "",
//                    Nationality = SampleNation,
//                    Groups = new List<Group> {SampleGroup},
//                    City = "bb",
//                    Country = SampleNation.Name,
//                    Fax = "654651654",
//                    HouseNo = "2",
//                    Street = "ss",
//                    Status = User.AccountStatus.Activated,
//                    State = "ss"
//                }
//            };

//            var mockUserRepo = new Mock<IUserRepository>();
//            mockUserRepo.Setup(r => r.Save(It.IsAny<User>())).Callback<User>(m => SampleRepoSaveCallCount++);
//            mockUserRepo.Setup(r => r.Get()).Returns(users);
//            mockUserRepo.Setup(r => r.Get(1)).Returns(users[0]);

//            SampleUserRepository = mockUserRepo.Object;
//        }

//        [TestInitialize]
//        public void InitialiseTests()
//        {
//            SampleGroup = new Group(1, "TDL CaT") { DocumentPrefix = "TDL" };
//            SampleNation = new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" };

//            PrepareSampleDocumentTypeRepository();
//            PrepareSampleDocumentComponentOrderingRepository();
//            PrepareGroupRepository();
//            PrepareMeetingRepository();
//            PrepareSampleClassificationRepository();
//            PrepareSampleReleasabilityRepository();
//            PrepareSampleItemRepository();
//            PrepareSampleFileRepository();
//            PrepareUserRepository();
//            PrepareSampleChangeProposalRepository();
//            PrepareSampleMovementsRepository();
//            PrepareSampleMovementsHistoryRepository();
//            PrepareSampleRevisionHistoryRepository();
//        }
//        #endregion

//        [TestMethod]
//        public void NewDocumentActionReturnsWithCorrectView()
//        {
//            DocumentGenerationController controller = new DocumentGenerationController(SampleGroupRepository, SampleMeetingRepository, SampleFileRepository,
//                SampleClassificationRepository, SampleDncoRepository, SampleItemRepository, SampleDocumentTypeRepository, SampleReleasabilityRepository,
//                SampleUserRepository, SampleChangeProposalRepository, SampleMovementHistoryRepository, SampleMovementRepository, SampleRevisionHistoryRepository)
//            {
//                ControllerContext = MockSessionContext()
//            };

//            var returnedAction = controller.NewDocument(1, 1, 0);

//            Assert.IsNotNull(returnedAction);
//        }

//        [TestMethod]
//        public void UpdateDocumentActionUpdatesModelCorrectly()
//        {
//            DocumentGenerationController controller = new DocumentGenerationController(SampleGroupRepository,SampleMeetingRepository, SampleFileRepository,
//                SampleClassificationRepository, SampleDncoRepository, SampleItemRepository, SampleDocumentTypeRepository,SampleReleasabilityRepository,
//                SampleUserRepository, SampleChangeProposalRepository,SampleMovementHistoryRepository, SampleMovementRepository,SampleRevisionHistoryRepository)
//            {
//                ControllerContext = MockSessionContext()
//            };

//            var returnedAction = controller.UpdateDocumentName("Classified", "Classification");

//            var model = controller.Session["model"];

//            Assert.IsNotNull(model);
//            Assert.IsFalse(string.IsNullOrEmpty((returnedAction).ToString()));
//        }

//        [TestMethod]
//        public void NewChangeProposalSavedToDatabase()
//        {
//            DocumentGenerationController controller = new DocumentGenerationController(SampleGroupRepository, SampleMeetingRepository, SampleFileRepository,
//                SampleClassificationRepository, SampleDncoRepository, SampleItemRepository, SampleDocumentTypeRepository, SampleReleasabilityRepository,
//                SampleUserRepository, SampleChangeProposalRepository, SampleMovementHistoryRepository, SampleMovementRepository, SampleRevisionHistoryRepository)
//            {
//                ControllerContext = MockSessionContext(),
//            };
//            controller.Url=new UrlHelper(new RequestContext(controller.HttpContext,controller.RouteData),new RouteCollection());
            
//            controller.Session.Add("user",SampleUserRepository.Get().First().Id);

//            controller.CreateDocumentFile("TDL-SD-1-P5501-GBR-M1-R0");

//            Assert.AreEqual(1, ChangeProposalSavecount);
//        }

//        [TestMethod]
//        public void NewMovementHistorySaved()
//        {
//            DocumentGenerationController controller = new DocumentGenerationController(SampleGroupRepository, SampleMeetingRepository, SampleFileRepository,
//                SampleClassificationRepository, SampleDncoRepository, SampleItemRepository, SampleDocumentTypeRepository, SampleReleasabilityRepository,
//                SampleUserRepository, SampleChangeProposalRepository, SampleMovementHistoryRepository, SampleMovementRepository, SampleRevisionHistoryRepository)
//            {
//                ControllerContext = MockSessionContext(),
//            };
//            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, controller.RouteData), new RouteCollection());

//            controller.Session.Add("user", SampleUserRepository.Get().First().Id);

//            controller.CreateDocumentFile("TDL-SD-1-P5501-GBR-M1-R0");

//            Assert.AreEqual(1,MovementHistorySaveCount);
//        }

//        [TestMethod]
//        public void NewRevisionHistorySaved()
//        {
//            DocumentGenerationController controller = new DocumentGenerationController(SampleGroupRepository, SampleMeetingRepository, SampleFileRepository,
//                SampleClassificationRepository, SampleDncoRepository, SampleItemRepository, SampleDocumentTypeRepository, SampleReleasabilityRepository,
//                SampleUserRepository, SampleChangeProposalRepository, SampleMovementHistoryRepository, SampleMovementRepository, SampleRevisionHistoryRepository)
//            {
//                ControllerContext = MockSessionContext(),
//            };
//            controller.Url = new UrlHelper(new RequestContext(controller.HttpContext, controller.RouteData), new RouteCollection());

//            controller.Session.Add("user", SampleUserRepository.Get().First().Id);

//            controller.CreateDocumentFile("TDL-SD-1-P5501-GBR-M1-R0");

//            Assert.AreEqual(1, RevisionHistorySaveCount);
//        }
//    }
//}
