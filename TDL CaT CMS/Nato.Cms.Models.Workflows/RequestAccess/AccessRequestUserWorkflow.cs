using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class AccessRequestUserWorkflow : IAccessRequestWorkflow
    {
        private IAccessRequest m_request;

        private INatoRankTitleRepository m_rankTitleRepository;

        private IParticipatingEntityRepository m_participatingEntityRepository;

        private IUserRepository m_userRepository;

        public AccessRequestUserWorkflow(IAccessRequest request,
            INatoRankTitleRepository rankTitleRepository, IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository)
        {
            m_request = request;
            m_rankTitleRepository = rankTitleRepository;
            m_participatingEntityRepository = participatingEntityRepository;
            m_userRepository = userRepository;
        }

        public void StoreRequest()
        {
            var requestingUser = GetUserModel();
            m_userRepository.Save(requestingUser);


        }

        /// <summary>
        /// Creates a User model using data from a Request Access view model.
        /// </summary>
        /// <param name="model">The model to get the user data from.</param>
        /// <returns>User model from the passed data.</returns>
        private User GetUserModel()
        {
            var rankTitleId = GetRankTitleId();
            var rankOrTitle = m_rankTitleRepository.Get(rankTitleId);

            var nationality = m_participatingEntityRepository.Get<Nation>(m_request.NationId);
            var country = m_participatingEntityRepository.Get<Nation>(m_request.CountryId);

            var userModel = new User
            {
                Status = m_request.Status,
                SubStatus = GetSubStatus(),

                NatoRankTitle = rankOrTitle,
                LastName = m_request.LastName,
                FirstName = m_request.FirstName,
                Nationality = nationality,

                AssociatedBody = GetAssociatedBody(),
                Organisation = GetOrganisation(),
                Position = m_request.Position,

                Email = m_request.Email,
                AdditionalEmail = m_request.AdditionalEmail,

                NsnDsn = m_request.NsnDsn,
                Phone = m_request.Phone,
                Fax = m_request.Fax,

                AddressLine1 = m_request.AddressLine1,
                AddressLine2 = m_request.AddressLine2,
                AddressLine3 = m_request.AddressLine3,
                City = m_request.City,
                State = m_request.State,
                ZipCode = m_request.ZipCode,
                Country = country
            };

            return userModel;
        }

        /// <summary>
        /// Gets the RankTitleId from RankId or TitleId, depending on which was selected.
        /// </summary>
        /// <param name="model">Request Access data to get the ID from.</param>
        /// <returns>The RankTitleId from the passed view model.</returns>
        private int GetRankTitleId()
        {
            var rankTitleId = default(int);

            if (m_request.RankId != null)
            {
                rankTitleId = m_request.RankId.Value;
            }
            else
            {
                rankTitleId = m_request.TitleId.Value;
            }

            return rankTitleId;
        }

        /// <summary>
        /// Gets the organisation the user has selected or entered.
        /// </summary>
        /// <param name="model">View model to get the data from.</param>
        /// <returns>String representation of the selected organisation.</returns>
        private string GetOrganisation()
        {
            var organisation = string.Empty;

            if (m_request.OrganisationId == (int)User.NatoOrganisations.NHQC3S)
            {
                var supportStaffGroup = m_participatingEntityRepository.Get<SupportStaff>((int)m_request.AssociatedBodyId);
                organisation = supportStaffGroup.Name;
            }
            else if (m_request.OrganisationId != null)
            {
                var natoBody = m_participatingEntityRepository.Get<NatoBody>((int)m_request.OrganisationId);
                organisation = natoBody.Name;
            }
            else
            {
                organisation = m_request.Organisation;
            }

            return organisation;
        }

        /// <summary>
        /// Gets the SubStatus value from the passed request.
        /// </summary>
        /// <returns>Chosen sub status if it is required, null otherwise.</returns>
        private User.SubStatuses? GetSubStatus()
        {
            var subStatus = default(User.SubStatuses?);

            if (m_request.Status == User.Statuses.Military || m_request.Status == User.Statuses.Industry)
            {
                subStatus = null;
            }
            else
            {
                subStatus = m_request.SubStatus;
            }

            return subStatus;
        }

        /// <summary>
        /// Gets the associated body from the model request.
        /// </summary>
        /// <param name="model">The view model to get the data from.</param>
        /// <returns>Associated body if user selected one, null otherwise.</returns>
        private ParticipatingEntity GetAssociatedBody()
        {
            var associatedBody = default(ParticipatingEntity);

            if (m_request.OrganisationId == null)
            {
                associatedBody = null;
            }
            else if (m_request.OrganisationId != (int)User.NatoOrganisations.NHQC3S)
            {
                associatedBody = m_participatingEntityRepository.Get<NatoBody>((int)m_request.OrganisationId);
            }
            else if (m_request.OrganisationId == (int)User.NatoOrganisations.NHQC3S)
            {
                associatedBody = m_participatingEntityRepository.Get<SupportStaff>((int)m_request.AssociatedBodyId);
            }

            return associatedBody;
        }
    }
}
