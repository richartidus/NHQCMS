using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DocumentService;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Unit tests for the Record of movement and revisions data block writer used in word document generation
    /// </summary>
    [TestClass]
    public class RecordOfMovementAndRevisionsDataBlockWriterTests
    {
        /// <summary>
        /// Releasability used by all the tests
        /// </summary>
        private Releasability Releasability { get; set; }

        /// <summary>
        /// Classification used by all the tests
        /// </summary>
        private Classification Classification { get; set; }

        /// <summary>
        /// Capability Team used by all the tests
        /// </summary>
        private Group TdlCat { get; set; }

        /// <summary>
        /// Change Proposal used in the tests
        /// </summary>
        private ChangeProposal ChangeProposal { get; set; }

        /// <summary>
        /// Meeting 12 used in the tests
        /// </summary>
        private Meeting MeetingTwelve { get; set; }

        /// <summary>
        /// Meeting 13 used in the tests
        /// </summary>
        private Meeting MeetingThirteen { get; set; }

        /// <summary>
        /// Meeting 15 used in the tests
        /// </summary>
        private Meeting MeetingFifteen { get; set; }

        /// <summary>
        /// Meeting 14 used in tests
        /// </summary>
        private Meeting MeetingFourteen { get; set; }

        /// <summary>
        /// Meeting 16 used in tests
        /// </summary>
        private Meeting MeetingSixteen { get; set; }

        /// <summary>
        /// Section B object
        /// </summary>
        private Section B { get; set; }

        /// <summary>
        /// Section C object
        /// </summary>
        private Section C { get; set; }

        /// <summary>
        /// Initilise items required by all the tests
        /// </summary>
        [TestInitialize]
        public void InitiliseTestItems()
        {
            SetupChangeProposal();
            SetupReleasability();
            SetupClassification();
            SetupTdlCat();
            SetupMeetingTwelve();
            SetupMeetingThirteen();
            SetupMeetingFourteen();
            SetupMeetingFifteen();
            SetupMeetingSixteen();
            SetupSectionB();
            SetupSectionC();
        }

        /// <summary>
        /// Change proposal with a revision 0 prints correctly
        /// </summary>
        [TestMethod]
        public void WriteDataBlock_ChangeProposalWithRevisionZero_CorrectDataBlockReturned()
        {
            const string expectedResults = "M12 R0,";

            ChangeProposal.NewRevision(MeetingTwelve, Classification, Releasability);

            AssertDatablockSameAsExpected(expectedResults);
        }

        /// <summary>
        /// Change proposal with a revision 0 prints correctly
        /// </summary>
        [TestMethod]
        public void
            WriteDataBlock_ChangeProposalWithRevisionOneRaisedAtSameMeetingAsRevisionZero_CorrectDataBlockReturned()
        {
            var expectedResults = new[]
            {
                "M12 R0,",
                "M12 R1,",
            };

            var revisionZeroPublishedToB = new Movement(ChangeProposal, B, MeetingTwelve)
            {
                MovedTime = MeetingTwelve.Start.Subtract(new TimeSpan(4, 0, 0, 0))
            };
            var revisionOnePublishedToB = new Movement(ChangeProposal, B, MeetingTwelve)
            {
                MovedTime = MeetingTwelve.Start.Subtract(new TimeSpan(2, 0, 0, 0))
            };
            ChangeProposal.Movements.Add(revisionZeroPublishedToB);
            ChangeProposal.Movements.Add(revisionOnePublishedToB);

            ChangeProposal.NewRevision(MeetingTwelve, Classification, Releasability).SetToApproved(DateTime.Now);
            ChangeProposal.NewRevision(MeetingTwelve, Classification, Releasability);

            AssertDatablockSameAsExpected(expectedResults);
        }

        /// <summary>
        /// Change proposal with a revision 0 prints correctly
        /// </summary>
        [TestMethod]
        public void
            WriteDataBlock_ChangeProposalWithRevisionOneRaisingRevisionTwoAtMeetingThirteen_CorrectDataBlockReturned()
        {
            var expectedResults = new[]
            {
                "M12 R0,",
                "M12 R1, B",
                "M13 R2,"
            };

            var movedToB = new Movement(ChangeProposal, B, MeetingTwelve) { MovedTime = MeetingTwelve.Start.AddDays(1) };

            ChangeProposal.Movements.Add(movedToB);
            ChangeProposal.NewRevision(MeetingTwelve, Classification, Releasability).SetToApproved(DateTime.Now);
            ChangeProposal.NewRevision(MeetingTwelve, Classification, Releasability).SetToApproved(DateTime.Now);
            ChangeProposal.NewRevision(MeetingThirteen, Classification, Releasability);

            AssertDatablockSameAsExpected(expectedResults);
        }

        /// <summary>
        /// Change proposal with a revision 0 prints correctly
        /// </summary>
        [TestMethod]
        public void
            WriteDataBlock_ChangeProposalWithRevisionOneRaisedAtNextMeetingToRevisionZero_CorrectDataBlockReturned()
        {
            var expectedResults = new[]
            {
                "M12 R0, B",
                "M13 R1,",
            };

            var movedToB = new Movement(ChangeProposal, B, MeetingTwelve) { MovedTime = MeetingTwelve.Start.AddDays(1) };

            ChangeProposal.Movements.Add(movedToB);
            ChangeProposal.NewRevision(MeetingTwelve, Classification, Releasability).SetToApproved(DateTime.Now);
            ChangeProposal.NewRevision(MeetingThirteen, Classification, Releasability);

            AssertDatablockSameAsExpected(expectedResults);
        }

        /// <summary>
        /// An example where there have been multiple revisions and meetings
        /// </summary>
        [TestMethod]
        public void WriteDataBlock_ComplexRevisionAndMovementHistroyExample_CorrectDataBlockReturned()
        {
            var expectedResults = new[]
            {
                "M12 R0, B",
                "M13 R1, B",
                "M14 R1, B",
                "M15 R1, C",
                "M16 R2,"
            };

            var movedToB = new Movement(ChangeProposal, B, MeetingTwelve) { MovedTime = MeetingTwelve.Start.AddDays(1) };
            var keptAtB = new Movement(ChangeProposal, B, MeetingThirteen)
            {
                MovedTime = MeetingThirteen.Start.AddDays(1)
            };

            var keptAtBAgain = new Movement(ChangeProposal, B, MeetingFourteen)
            {
                MovedTime = MeetingFourteen.Start.AddDays(1)
            };

            var movedToC = new Movement(ChangeProposal, C, MeetingFifteen)
            {
                MovedTime = MeetingFifteen.Start.AddDays(1)
            };

            ChangeProposal.Movements.Add(movedToB);
            ChangeProposal.Movements.Add(keptAtB);
            ChangeProposal.Movements.Add(keptAtBAgain);
            ChangeProposal.Movements.Add(movedToC);
            ChangeProposal.NewRevision(MeetingTwelve, Classification, Releasability).SetToApproved(DateTime.Now);
            ChangeProposal.NewRevision(MeetingThirteen, Classification, Releasability).SetToApproved(DateTime.Now);
            ChangeProposal.NewRevision(MeetingSixteen, Classification, Releasability);

            AssertDatablockSameAsExpected(expectedResults);
        }

        /// <summary>
        /// Set up meeting fourteen
        /// </summary>
        private void SetupMeetingFourteen()
        {
            MeetingFourteen = new Meeting(14, DateTime.Now.AddMonths(2), DateTime.Now.AddMonths(2).AddDays(1), TdlCat);
        }

        /// <summary>
        /// Sets up the meeting sixteen object
        /// </summary>
        private void SetupMeetingSixteen()
        {
            MeetingSixteen = new Meeting(16, DateTime.Now.AddMonths(4), DateTime.Now.AddMonths(4).AddDays(1), TdlCat);
        }

        /// <summary>
        /// Sets up the meeting fifteen object
        /// </summary>
        private void SetupMeetingFifteen()
        {
            MeetingFifteen = new Meeting(15, DateTime.Now.AddMonths(3), DateTime.Now.AddMonths(3).AddDays(1), TdlCat);
        }

        private void SetupSectionC()
        {
            C = new Section("C", 2, true, true, true);
        }

        /// <summary>
        /// Sets up Section B movement
        /// </summary>
        private void SetupSectionB()
        {
            B = new Section("B", 1, true, true, true);
        }

        /// <summary>
        /// Sets up the meeting 13 object
        /// </summary>
        private void SetupMeetingThirteen()
        {
            MeetingThirteen = new Meeting(13, DateTime.Now.AddMonths(1), DateTime.Now.AddMonths(1).AddDays(1), TdlCat);
        }

        /// <summary>
        /// Sets up the meeting 12 object
        /// </summary>
        private void SetupMeetingTwelve()
        {
            MeetingTwelve = new Meeting(12, DateTime.Now, DateTime.Now.AddDays(1), TdlCat);
        }

        /// <summary>
        /// Sets up the TDL CaT group
        /// </summary>
        private void SetupTdlCat()
        {
            TdlCat = new Group("TDL CaT");
        }

        /// <summary>
        /// Sets up the classification
        /// </summary>
        private void SetupClassification()
        {
            Classification = new Classification("NATO Unclassified");
        }

        /// <summary>
        /// Sets up the releasabilty object
        /// </summary>
        private void SetupReleasability()
        {
            Releasability = new Releasability("NATO Only");
        }

        /// <summary>
        /// Setsup the change proposal
        /// </summary>
        private void SetupChangeProposal()
        {
            var documentType = new CapabilityTeamDocumentType("Change Proposal", false);
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new Account()
            {
                User = new User()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Nationality = documentOwner
                }
            };

            var configurationItem = new ConfigurationItem("STANAG 5516", "5516", documentOwner, custodian);

            ChangeProposal = new ChangeProposal("SD-1234-5516-GBR-M12", documentOwner, configurationItem, 1234, documentType, GroupModels.GetValidGroup(), 0);
        }

        /// <summary>
        /// Asserts that the data block produced for the Change proposal matches the expected results
        /// </summary>
        /// <param name="expectedResults"></param>
        private void AssertDatablockSameAsExpected(params string[] expectedResults)
        {
            var blockWriter = new RecordOfMovementAndRevisionsDataBlockWriter();
            var result = blockWriter.WriteDataBlock(ChangeProposal);

            Assert.IsTrue(expectedResults.SequenceEqual(result));
        }
    }
}
