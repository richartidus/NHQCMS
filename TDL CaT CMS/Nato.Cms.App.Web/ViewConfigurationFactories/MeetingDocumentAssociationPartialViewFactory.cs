using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

namespace Nato.Cms.App.Web.ViewConfigurationFactories
{
    /// <summary>
    /// Constructs a <see cref="ViewConfiguration"/> object containing information on how to construct a view for
    /// associating an existing <see cref="Document"/> to a previous meeting.
    /// </summary>
    public class MeetingDocumentAssociationPartialViewFactory
    {
        /// <summary>
        /// User that the view is being built for.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Group that the <see cref="Document"/> is being associated to a <see cref="Meeting"/> for.
        /// </summary>
        private readonly Group _group;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentAssociationPartialViewFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">The user creating a new document.</param>
        /// <param name="group">Group document is being generated from.</param>
        public MeetingDocumentAssociationPartialViewFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group group)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _group = group;
        }

        /// <summary>
        /// Constructs a <see cref="ViewConfiguration"/> from the <see cref="DocumentType"/> provided.
        /// </summary>
        /// <param name="documentType"><see cref="DocumentType"/> to construct <see cref="ViewConfiguration"/> from.</param>
        /// <returns><see cref="ViewConfiguration"/>, constructed from the <see cref="DocumentType"/> provided.</returns>
        public ViewConfiguration GetPartialViewForDocumentType(DocumentType documentType)
        {
            var result = default(ViewConfiguration);
            Validate();

            switch (documentType.Name)
            {
                case "WorkingPaper":
                    break;
                case "InformationPaper":
                    break;
                case "Presentation":
                    break;
                case "Change Proposal":
                    break;
                default:
                    throw new InvalidDocumentTypeException(
                        $"Document type '{documentType.Name}' is not a valid type to be associated to previous meetings.");
            }

            return result;
        }

        /// <summary>
        /// Validate that the factory is in a state to construct a <see cref="ViewConfiguration"/>.
        /// </summary>
        private void Validate()
        {
            if (GroupHasClosedMeetings() == false)
            {
                throw new NoClosedMeetingException($"Group {_group.Name} with an Id of '{_group.Id}' does not contain a closed meeting.");
            }
        }

        /// <summary>
        /// Returns a value indicating whether the <see cref="Group"/> has a <see cref="Meeting"/> that
        /// has a status of <see cref="MeetingStatus.Closed"/>.
        /// </summary>
        /// <returns>
        /// Boolean value as to whether the <see cref="Group"/> has a <see cref="Meeting"/> that
        /// has a status of <see cref="MeetingStatus.Closed"/>.
        /// </returns>
        private bool GroupHasClosedMeetings()
        {
            return _group.Meetings.Any(meeting => meeting.Status == MeetingStatus.Closed);
        }
    }
}