using System;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock <see cref="Document"/> models for use in tests.
    /// </summary>
    public static class DocumentModels
    {
        /// <summary>
        /// Gets a valid Ac322 document.
        /// </summary>
        /// <param name="id">Id of the Ac322 document.</param>
        /// <returns>Valid Ac322 document</returns>
        public static Ac322Document GetValidAc322DocumentModel(int id = 1)
        {
           var document = new Ac322Document(
                DateTime.UtcNow.Year,
                1,
                Ac322DocumentSubType.Document,
                CommunityModels.GetValidCommunity(),
                GroupModels.GetValidBoardGroup(),
                UserModels.GetValidUser(),
                "Bl2342342342",
                DocumentOwnerModels.GetValidNatoBody(1),
                new PaperDocumentType("Type", false),
                id);
            document.SetCapabilityTeam(document.Group.Children.First());
            document.SetSubordinateGroup(document.CapabilityTeam.Children.First());
            document.ActionOfficers = new List<User>()
            {
                UserModels.GetValidUserWithAccount()
            };
            document.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }

        /// <summary>
        /// Gets a valid <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="id">The Id of the document.</param>
        /// <returns>A valid <see cref="ImsDocument"/>.</returns>
        public static Nhqc3sDocument GetValidNhqc3sDocument(int id = 1)
        {
            var document = new Nhqc3sDocument(
                new Branch(),
                34,
                2020,
                GroupModels.GetValidGroup(),
                UserModels.GetValidUser(),
                "nhq-c3s-document",
                DocumentOwnerModels.GetValidNatoBody(3),
                DocumentTypeModels.GetValidImsDocumentType());

            document.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }

        /// <summary>
        /// Gets a valid <see cref="ImstamDocument"/>.
        /// </summary>
        /// <param name="id">The Id of the document.</param>
        /// <returns>A valid <see cref="ImstamDocument"/>.</returns>
        public static ImstamDocument GetValidImstamDocument(int id = 1)
        {
            var document = new ImstamDocument(
                555,
                2018,
                GroupModels.GetValidCapabilityTeamGroup(),
                UserModels.GetValidUser(1),
                "Imstam-DOCUMENT",
                DocumentOwnerModels.GetValidNatoBody(1),
                DocumentTypeModels.GetValidImsDocumentType(),
                1);

            document.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }

        /// <summary>
        /// Gets a valid <see cref="ImsmDocument"/>.
        /// </summary>
        /// <param name="id">The Id of the document to set.</param>
        /// <returns>Valid document.</returns>
        public static ImsmDocument GetValidImsmDocument(int id = 1)
        {
            var document = new ImsmDocument(
                GroupModels.GetValidGroup(),
                UserModels.GetValidUser(),
                "Bl2342342342",
                DocumentOwnerModels.GetValidNatoBody(1),
                new PaperDocumentType("Type", false),
                id);

            document.ActionOfficers = new List<User>()
            {
                UserModels.GetValidUserWithAccount()
            };

            document.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }

        /// <summary>
        /// Gets a valid <see cref="McmDocument"/>.
        /// </summary>
        /// <returns>Valid document.</returns>
        public static McmDocument GetValidMcmDocument()
        {
            var document = new McmDocument(
                GroupModels.GetValidGroup(),
                UserModels.GetValidUser(1),
                "Bl2342342342",
                DocumentOwnerModels.GetValidNatoBody(1),
                DocumentTypeModels.GetValidImsDocumentType(),
                1);

            document.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }

        /// <summary>
        /// Gets a valid <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="ChangeProposal"/>.</param>
        /// <returns>Valid change proposal.</returns>
        public static ChangeProposal GetValidChangeProposal(int id = 1)
        {
            var document = new ChangeProposal(
                "EXA-DOC",
                NationModels.GetValidNation(),
                ConfigurationItemModels.GetValidConfigurationItem(),
                1,
                DocumentTypeModels.GetValidWorkingPaperDocumentType(),
                GroupModels.GetValidGroup(),
                id);

            var meetingForRevision = new Meeting(1, DateTime.UtcNow, DateTime.UtcNow.AddDays(4), GroupModels.GetValidGroup());
            document.NewRevision(meetingForRevision, ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }
    }
}
