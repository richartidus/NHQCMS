using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Service for information papers
    /// </summary>
    public class DocumentsService
    {

        private UnitOfWork m_unitOfWork;
        private ChangeProposalNumberBuilder m_proposalNumberBuilder;
        private DocumentModel m_documentModel;

        public DocumentsService(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
            m_proposalNumberBuilder = new ChangeProposalNumberBuilder(unitOfWork);
         
        }

        /// <summary>
        /// Gets the next information paper number for the current meeting/owner.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="owner">The owner of the document.</param>
        /// <returns>The next number to be used for a working paper.</returns>
        public string NextInformationPaperNumber(Meeting meeting, DocumentOwner originator)
        {
            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();
            return CreatePaperNumber(meeting, originator, informationPaperType);
        }

        /// <summary>
        /// Gets the next working paper number for the current meeting/owner.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="owner">The owner of the document.</param>
        /// <returns>The next number to be used for a working paper.</returns>
        public string NextWorkingPaperNumber(Meeting meeting, DocumentOwner originator)
        {
            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();
            return CreatePaperNumber(meeting, originator, workingPaperType);
        }

        private string CreatePaperNumber(Meeting meeting, DocumentOwner originator,
            PaperDocumentType paperType)
        {

            var nextPaperNumber = GetNextPaperSequenceNumber(meeting, originator, paperType);
            var documentNumberPrefix = string.Format("{0}-{1}-M{2:00}-{3}{4:00}-",
                meeting.Group.DocumentPrefix,
                originator.Abbreviation,
                meeting.Number,
                paperType.PaperTypeAbbreviaton,
                nextPaperNumber);

            return documentNumberPrefix;
        }

        /// <summary>
        /// Gets the next number for the specified paper type
        /// </summary>
        /// <param name="meeting"></param>
        /// <param name="originator"></param>
        /// <param name="paperType"></param>
        /// <returns></returns>
        private int GetNextPaperSequenceNumber(Meeting meeting, DocumentOwner originator,
            PaperDocumentType paperType)
        {
            var currentPaperNumber = GetRepository<Document>().Get(document =>
                document.Type.Id == paperType.Id
                && document.Originator.Id == originator.Id
                && document.Revisions.Count(revision => revision.Meeting.Id == meeting.Id && revision.RevisionNumber == 0) > 0)
                .Count();

            return currentPaperNumber + 1;
        }

       

        public string NewChangeProposalNumber(ChangeProposalType type, ConfigurationItem configurationItem, Meeting meeting, DocumentOwner origingator, MultiDocumentGroup multiDocumentGroup = default(MultiDocumentGroup))
        {
            const int NEW_CHANGE_PROPOSAL_NUMBER = 0;

            var newCpNumber = m_proposalNumberBuilder.GetChangeProposalDocumentNumber(
                type, configurationItem, origingator, meeting, NEW_CHANGE_PROPOSAL_NUMBER, multiDocumentGroup);

            return newCpNumber;
        }

        /// <summary>
        /// Generates a new document model
        /// </summary>
        /// <param name="document">Details of the document to create</param>
        public GenerateDocumentResult GenerateNewInformationPaper(DocumentModel newDocumentDetails,ClientContext sharePointContext)
        {
            m_documentModel = newDocumentDetails;

            var informationPaperType =
                GetRepository<PaperDocumentType>().GetInformationPaperType();
            var informationPaper = BuildDomainModel(informationPaperType);

            var revision = informationPaper.GetDraft();
            var fileType = GetRepository<FileType>().GetDocx();
            
            var file = new Models.Domain.File(informationPaper.DocumentNumber, fileType, m_documentModel.Author);
            revision.AttachFile(file);

            var informationPaperCreator = new BaseDocumentCreator(sharePointContext,
                  SharePointContentTypes.INFORMATION_PAPER, informationPaper);

            var result = new GenerateDocumentResult(file,informationPaperCreator.GenerateDocumentStream());           

            GetRepository<Paper>().Save(informationPaper);

            return result;
        }

        private Paper BuildDomainModel(PaperDocumentType paperType)
        {

            var documentNumber = CreatePaperNumber(m_documentModel.Meeting, m_documentModel.Author.GetParticipatingEntity(), paperType);
            
            var informationPaper = new Paper(documentNumber, m_documentModel.Author.GetParticipatingEntity(), paperType) { Title = m_documentModel.Title };
            informationPaper.NewRevision(m_documentModel.Meeting, m_documentModel.Classification, m_documentModel.Releasability);
            return informationPaper;
        }


        public GenerateDocumentResult GenerateNewWorkingPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            m_documentModel = newDocumentDetails;
            var workingPaperType =
            GetRepository<PaperDocumentType>().GetWorkingPaperType();
            var workingPaper = BuildDomainModel(workingPaperType);

            var revision = workingPaper.GetDraft();
            var fileType = GetRepository<FileType>().GetDocx();

            var file = new Models.Domain.File(workingPaper.DocumentNumber, fileType, m_documentModel.Author);
            revision.AttachFile(file);

            var informationPaperCreator = new BaseDocumentCreator(sharePointContext,
                  SharePointContentTypes.WORKING_PAPER, workingPaper);

            var result = new GenerateDocumentResult(file, informationPaperCreator.GenerateDocumentStream());

            GetRepository<Paper>().Save(workingPaper);

            return result;
        }

        public GenerateDocumentResult GenerateNewChangeProposal()
        {
            throw new NotImplementedException();
        }


        private GenericRepository<TEntity> GetRepository<TEntity>() where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }

    }
}
