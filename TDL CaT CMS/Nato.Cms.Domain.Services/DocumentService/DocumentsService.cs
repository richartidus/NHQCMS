using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services.DocumentService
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
        /// Gets the next document number for a working or information paper.
        /// </summary>
        /// <param name="documentType">The type of document to get the number for.</param>
        /// <param name="meeting">The meeting the document is against.</param>
        /// <param name="originatior">The originator of the document.</param>
        /// <returns>Next document number for the passed parameters.</returns>
        public string NextWorkingInformationPaperNumber(PaperDocumentType documentType, Meeting meeting,
            DocumentOwner originatior)
        {
            if (documentType.Id == GetRepository<PaperDocumentType>().GetWorkingPaperType().Id)
            {
                return NextWorkingPaperNumber(meeting, originatior);
            }
            if (documentType.Id == GetRepository<PaperDocumentType>().GetInformationPaperType().Id)
            {
                return NextInformationPaperNumber(meeting, originatior);
            }

            throw new NotImplementedException("Document type is not implemented.");
        }

        /// <summary>
        /// Gets the next information paper number for the current meeting/owner.
        /// </summary>
        /// <param name="meeting">The meeting the working paper is for.</param>
        /// <param name="originator">The owner of the document.</param>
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
        /// <param name="originator">The owner of the document.</param>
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
            var documentNumberPrefix = string.Format("{0}-{1}-M{2:00}-{3}{4:00}",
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
            var newCpNumber = m_proposalNumberBuilder.GetChangeProposalDocumentNumber(
                type, configurationItem, origingator, meeting,multiDocumentGroup);
       
            return newCpNumber;
        }

        /// <summary>
        /// Generates a new document model
        /// </summary>
        /// <param name="document">Details of the document to create</param>
        public int GenerateNewInformationPaper(DocumentModel newDocumentDetails,ClientContext sharePointContext)
        {
            var informationPaperType =
                GetRepository<PaperDocumentType>().GetInformationPaperType();

            return GenerateNewPaper(informationPaperType,newDocumentDetails,sharePointContext,SharePointContentTypes.INFORMATION_PAPER);
        }

        private Paper BuildDomainModel(PaperDocumentType paperType)
        {

            var documentNumber = CreatePaperNumber(m_documentModel.Meeting, m_documentModel.Author.GetParticipatingEntity(), paperType);
            
            var informationPaper = new Paper(documentNumber, m_documentModel.Author.GetParticipatingEntity(), paperType) { Title = m_documentModel.Title };
            informationPaper.NewRevision(m_documentModel.Meeting, m_documentModel.Classification, m_documentModel.Releasability);
            return informationPaper;
        }


        public int GenerateNewWorkingPaper(DocumentModel newDocumentDetails, ClientContext sharePointContext)
        {
            var workingPaperType =
            GetRepository<PaperDocumentType>().GetWorkingPaperType();
            return GenerateNewPaper(workingPaperType,newDocumentDetails,sharePointContext,SharePointContentTypes.WORKING_PAPER);
        }

        public int CreateNewWorkingPaper(DocumentModel newDocumentDetails)
        {
            m_documentModel = newDocumentDetails;

            var workingPaperType = GetRepository<PaperDocumentType>().GetWorkingPaperType();
            var paper = BuildDomainModel(workingPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        public int CreateNewInformationPaper(DocumentModel newDocumentDetails)
        {
            m_documentModel = newDocumentDetails;

            var informationPaperType = GetRepository<PaperDocumentType>().GetInformationPaperType();
            var paper = BuildDomainModel(informationPaperType);
            GetRepository<Paper>().Save(paper);

            return paper.Id;
        }

        private int GenerateNewPaper(PaperDocumentType type, DocumentModel newDocumentDetails,
            ClientContext sharePointContext,SharePointContentTypes contentType)
        {
            m_documentModel = newDocumentDetails;

           
            var paper = BuildDomainModel(type);
            var revision = paper.GetUnpublishedRevision();
            var fileType = GetRepository<FileType>().GetDocx();

            var file = new Models.Domain.File(paper.DocumentNumber + "-R" + revision.RevisionNumber, fileType, m_documentModel.Author);
            revision.AttachFile(file);

            var paperCreator = new BaseDocumentCreator(sharePointContext,
                  contentType, paper);

            var result = new GenerateDocumentResult(file, paperCreator.GenerateDocumentStream());

            GetRepository<Paper>().Save(paper);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, revision, paperCreator.GenerateDocumentStream(), GetRepository<FileType>().GetDocx());
            sharePointDraftCreator.SaveDraft();

            return paper.Id;
        }

        public int GenerateNewChangeProposal(ChangeProposalModel changeProposalDetails, ClientContext sharePointContext)
        {

            var changeProposalType = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var cpLongNumber = NewChangeProposalNumber(changeProposalDetails.ChangeProposalType,changeProposalDetails.ConfigurationItem,
                changeProposalDetails.Meeting,changeProposalDetails.Author.GetParticipatingEntity(),changeProposalDetails.MultiDocumentGroup);

            var cpNumber = m_proposalNumberBuilder.GetNextChangeProposalNumber(changeProposalDetails.ConfigurationItem,changeProposalDetails.Meeting);

            var changeProposal = new ChangeProposal(cpLongNumber, changeProposalDetails.Author.GetParticipatingEntity(),
                changeProposalDetails.ConfigurationItem,cpNumber,changeProposalType);

            changeProposal.NewRevision(changeProposalDetails.Meeting,changeProposalDetails.Classification,changeProposalDetails.Releasability);

            changeProposal.CoordinatedImplementationRequired = changeProposalDetails.CoordinatedImplementation;
            changeProposal.NatoEffectiveDate = changeProposalDetails.Ned;
            changeProposal.TargetEdition = changeProposalDetails.TargetEdition;
            changeProposal.Title = changeProposalDetails.Title;

            if (changeProposalDetails.ChangeProposalType == ChangeProposalType.MultiLink)
            {
                if (changeProposalDetails.MultiDocumentGroup != null)
                {
                    changeProposal.ChangeProposalGroup = changeProposalDetails.MultiDocumentGroup;
                }
                else
                {
                    var nextDocumentGroupNumber =
                        m_proposalNumberBuilder.GetNextMultiLinkNumber(changeProposalDetails.Meeting.Group);
                    var newDocumentGroup = new MultiDocumentGroup(changeProposalDetails.Meeting.Group, nextDocumentGroupNumber);
                    changeProposal.ChangeProposalGroup = newDocumentGroup;
                }
            }

            var changeProposalCreator = DocumentCreatorFactory.GetChangeProposalDocumentCreator(
                  sharePointContext, changeProposal);

            var revision = changeProposal.GetUnpublishedRevision();
            var fileType = GetRepository<FileType>().GetDocx();
            var file = new Models.Domain.File(changeProposal.DocumentNumber, fileType, changeProposalDetails.Author);
            revision.AttachFile(file);

            GetRepository<ChangeProposal>().Save(changeProposal);

            var sharePointDraftCreator = new SharePointDraftCreator(sharePointContext, revision, changeProposalCreator.GenerateDocumentStream(), GetRepository<FileType>().GetDocx());
            sharePointDraftCreator.SaveDraft();

            return changeProposal.Id;
        }

        public int CreateNewChangeProposal(ChangeProposalModel changeProposalDetails)
        {
            var changeProposalType = GetRepository<CapabilityTeamDocumentType>().GetChangeProposalType();
            var cpLongNumber = NewChangeProposalNumber(changeProposalDetails.ChangeProposalType, changeProposalDetails.ConfigurationItem,
                changeProposalDetails.Meeting, changeProposalDetails.Author.GetParticipatingEntity(), changeProposalDetails.MultiDocumentGroup);

            var cpNumber = m_proposalNumberBuilder.GetNextChangeProposalNumber(changeProposalDetails.ConfigurationItem, changeProposalDetails.Meeting);

            var changeProposal = new ChangeProposal(cpLongNumber, changeProposalDetails.Author.GetParticipatingEntity(),
                changeProposalDetails.ConfigurationItem, cpNumber, changeProposalType);

            changeProposal.NewRevision(changeProposalDetails.Meeting, changeProposalDetails.Classification, changeProposalDetails.Releasability);

            changeProposal.CoordinatedImplementationRequired = changeProposalDetails.CoordinatedImplementation;
            changeProposal.NatoEffectiveDate = changeProposalDetails.Ned;
            changeProposal.TargetEdition = changeProposalDetails.TargetEdition;
            changeProposal.Title = changeProposalDetails.Title;

            if (changeProposalDetails.ChangeProposalType == ChangeProposalType.MultiLink)
            {
                if (changeProposalDetails.MultiDocumentGroup != null)
                {
                    changeProposal.ChangeProposalGroup = changeProposalDetails.MultiDocumentGroup;
                }
                else
                {
                    var nextDocumentGroupNumber =
                        m_proposalNumberBuilder.GetNextMultiLinkNumber(changeProposalDetails.Meeting.Group);
                    var newDocumentGroup = new MultiDocumentGroup(changeProposalDetails.Meeting.Group, nextDocumentGroupNumber);
                    changeProposal.ChangeProposalGroup = newDocumentGroup;
                }
            }

            GetRepository<ChangeProposal>().Save(changeProposal);

            return changeProposal.Id;
        }


        private GenericRepository<TEntity> GetRepository<TEntity>() where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }

        /// <summary>
        /// Starts a phase of a collaboration on a document revision
        /// </summary>
        /// <param name="endDate">End date for the collaboration</param>
        /// <param name="revision">Revision to be collaborated on</param>
        /// <param name="collaborators">People to collaborate on document</param>
        /// <returns>Created collaboration document</returns>
        public DocumentCollaboration StartCollaboration(DateTime endDate,Revision revision,IEnumerable<Collaborator>collaborators)
        {
            ValidateStartCollaborationParameters(endDate,revision, collaborators);

            var collaboration = new DocumentCollaboration(endDate, revision);
            collaboration.Revision.SetToUnderCollaboration();

            foreach (var collaborator in collaborators)
            {
                collaboration.Collaborators.Add(collaborator);
            }
           
            GetRepository<DocumentCollaboration>()
                .Save(collaboration);

            return collaboration;                       
        }

        /// <summary>
        /// Ensures the values for starting a collaboration are valid
        /// </summary>
        /// <param name="endDate">End date of collaboration to be validated</param>
        /// <param name="revision">Revision to be validated</param>
        /// <param name="collaborators">Collaborators to be validated</param>
        private static void ValidateStartCollaborationParameters(DateTime endDate,Revision revision, IEnumerable<Collaborator> collaborators)
        {
            if (endDate.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("Collaboration cannot be set to end before today","endDate");
            if (revision == null)
                throw new ArgumentNullException("revision");
            if (revision.Status != RevisionStatus.Draft)
                throw new ArgumentException("Revision must be in draft to start collaboration", "revision");
            if (collaborators == null)
                throw new ArgumentNullException("collaborators");
            if (!collaborators.Any())
                throw new ArgumentException("Cannot start collaboration without collaborators", "collaborators");

            var numberOfDuplicatedCollaborators = collaborators.GroupBy(collaborator => collaborator.User.Id)
                .Count(x => x.Count()>1);

            if (numberOfDuplicatedCollaborators > 0)
                throw new ArgumentException("The list of collaborators contains duplicates","collaborators");
               
            


        }
    }
}
