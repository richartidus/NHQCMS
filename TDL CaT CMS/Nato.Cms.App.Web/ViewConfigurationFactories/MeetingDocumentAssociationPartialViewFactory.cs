using System.Linq;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.MeetingDocumentAssociation;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;

namespace Nato.Cms.App.Web.ViewConfigurationFactories
{
    /// <summary>
    /// Constructs a <see cref="ViewDto"/> object containing information on how to construct a view for
    /// associating an existing <see cref="Document"/> to a previous meeting.
    /// </summary>
    public class MeetingDocumentAssociationPartialViewFactory
    {
        /// <summary>
        /// Name of the view for associating a Working Paper.
        /// </summary>
        private const string WorkingPaperPartial = "_WorkingPaper";

        /// <summary>
        /// Name of the view for associating a Information Paper.
        /// </summary>
        private const string InformationPaperPartial = "_InformationPaper";

        /// <summary>
        /// Name of the view for associating a Presentation.
        /// </summary>
        private const string PresentationPartial = "_Presentation";

        /// <summary>
        /// Name of the view for associating a <see cref="ChangeProposal"/>.
        /// </summary>
        private const string ChangeProposalPartial = "_ChangeProposal";

        /// <summary>
        /// User that the view is being built for.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service for interaction with <see cref="DocumentOwner"/>.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// Builder for <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentAssociationPartialViewFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">The user creating a new document.</param>
        /// <param name="documentOwnerService">Service for interaction with <see cref="DocumentOwner"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        public MeetingDocumentAssociationPartialViewFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            DocumentOwnerService<DocumentOwner> documentOwnerService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _documentOwnerService = documentOwnerService;
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder;
            _classificationEditorModelBuilder = classificationEditorModelBuilder;
        }

        /// <summary>
        /// Constructs a <see cref="ViewConfiguration"/> from the <see cref="DocumentType"/> provided.
        /// </summary>
        /// <param name="documentType"><see cref="DocumentType"/> to construct <see cref="ViewConfiguration"/> from.</param>
        /// <param name="group">Group that the view is for.</param>
        /// <returns><see cref="ViewConfiguration"/>, constructed from the <see cref="DocumentType"/> provided.</returns>
        public ViewDto GetPartialViewForDocumentType(DocumentType documentType, Group group)
        {
            var result = default(ViewDto);
            Validate(group);

            switch (documentType.Name)
            {
                case "Working Paper":
                case "Information Paper":
                case "Presentation":
                    result = GetPaperView(documentType, group);
                    break;
                case "Change Proposal":
                    result = GetChangeProposalView(group);
                    break;
                default:
                    throw new InvalidDocumentTypeException(
                        $"Document type '{documentType.Name}' is not a valid type to be associated to previous meetings.");
            }

            return result;
        }

        /// <summary>
        /// Retrieve the <see cref="ViewDto"/> for a <see cref="Paper"/>.
        /// </summary>
        /// <param name="documentType">The <see cref="DocumentType"/> of the <see cref="Paper"/>.</param>
        /// <param name="group">The <see cref="Group"/> to construct the Dto from. </param>
        /// <returns>The <see cref="ViewDto"/> for a <see cref="Paper"/>.</returns>
        private ViewDto GetPaperView(DocumentType documentType, Group group)
        {
            var paperDocumentType = GetPaperDocumentType(documentType);
            var viewName = GetPaperViewName(documentType);

            var viewModel = new PaperMeetingAssociationViewModelBuilder(
                _unitOfWork,
                _currentUser,
                group,
                _documentOwnerService,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder)
                .WithPaperType(paperDocumentType)
                .Build();

            return new ViewDto(viewName, viewModel);
        }

        /// <summary>
        /// Retrieve the <see cref="ViewDto"/> for a <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to construct the DTo from.</param>
        /// <returns>The <see cref="ViewDto"/> for a <see cref="ChangeProposal"/></returns>
        private ViewDto GetChangeProposalView(Group group)
        {
            var viewDto = new ChangeProposalAssociationViewModelBuilder(
                _unitOfWork,
                _currentUser,
                group,
                _documentOwnerService,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder)
                .Build();

            return new ViewDto(ChangeProposalPartial, viewDto);
        }

        /// <summary>
        /// Validate that the factory is in a state to construct a <see cref="ViewConfiguration"/>.
        /// </summary>
        /// <param name="group">Group to validate.</param>
        private void Validate(Group group)
        {
            if (GroupHasClosedMeetings(group) == false)
            {
                throw new NoClosedMeetingException($"Group {group.Name} with an Id of '{group.Id}' does not contain a closed meeting.");
            }
        }

        /// <summary>
        /// Retrieve the name of the <see cref="Paper"/> association view for the provided <see cref="DocumentType"/>.
        /// </summary>
        /// <param name="documentType">The <see cref="DocumentType"/> to retrieve the view for.</param>
        /// <returns>Document type view name.</returns>
        private string GetPaperViewName(DocumentType documentType)
        {
            var viewName = default(string);
            switch (documentType.Name)
            {
                case "Working Paper":
                    viewName = WorkingPaperPartial;
                    break;
                case "Information Paper":
                    viewName = InformationPaperPartial;
                    break;
                case "Presentation":
                    viewName = PresentationPartial;
                    break;
                default:
                    throw new InvalidDocumentTypeException("Invalid Paper document type.");
            }

            return viewName;
        }

        /// <summary>
        /// Retrieve the <see cref="PaperDocumentType"/> from the <see cref="DocumentType"/>.
        /// </summary>
        /// <param name="documentType">The <see cref="DocumentType"/> to retrieve the <see cref="PaperDocumentType"/> from.</param>
        /// <returns>The <see cref="PaperDocumentType"/>, derived from the <see cref="DocumentType"/>.</returns>
        /// <exception cref="InvalidDocumentTypeException">
        /// Thrown if the name of the type does not match a valid <see cref="PaperDocumentType"/>.
        /// </exception>
        private PaperDocumentType GetPaperDocumentType(DocumentType documentType)
        {
            var paperDocumentType = default(PaperDocumentType);
            switch (documentType.Name)
            {
                case "Working Paper":
                    paperDocumentType = _unitOfWork.GetRepository<PaperDocumentType>().GetWorkingPaperType();
                    break;
                case "Information Paper":
                    paperDocumentType = _unitOfWork.GetRepository<PaperDocumentType>().GetInformationPaperType();
                    break;
                case "Presentation":
                    paperDocumentType = _unitOfWork.GetRepository<PaperDocumentType>().GetPresentationType();
                    break;
                default:
                    throw new InvalidDocumentTypeException("Invalid Paper document type.");
            }

            return paperDocumentType;
        }

        /// <summary>
        /// Returns a value indicating whether the <see cref="Group"/> has a <see cref="Meeting"/> that
        /// has a status of <see cref="MeetingStatus.Closed"/>.
        /// </summary>
        /// <returns>
        /// Boolean value as to whether the <see cref="Group"/> has a <see cref="Meeting"/> that
        /// has a status of <see cref="MeetingStatus.Closed"/>.
        /// </returns>
        /// <param name="group">Group to validate.</param>
        private bool GroupHasClosedMeetings(Group group)
        {
            return group.Meetings.Any(meeting => meeting.Status == MeetingStatus.Closed);
        }
    }
}