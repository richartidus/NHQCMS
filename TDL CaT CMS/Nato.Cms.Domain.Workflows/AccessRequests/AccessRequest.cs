using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Represents an access request.
    /// </summary>
    public class AccessRequest : IAccessRequestViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the user within the CMS database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the users rank or title.
        /// </summary>
        public int RankTitleId { get; set; }

        /// <summary>
        /// Gets or sets the rank/title of the user as a string. Used for views.
        /// </summary>
        public string RankTitle { get; set; }

        /// <summary>
        /// Gets or sets the nationality of the user as a string. Used for views.
        /// </summary>
        public string Nationality { get; set; }

        /// <summary>
        /// Gets or sets the delegation of the user as a string. Used for views.
        /// </summary>
        public string Delegation { get; set; }

        /// <summary>
        /// Gets or sets the ID of the group the user is requesting an account in.
        /// </summary>
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the role the user has requested in the group.
        /// </summary>
        public AccountRole? UserType { get; set; }

        /// <summary>
        /// Gets or sets the status the user belongs to.
        /// </summary>
        public Statuses? Status { get; set; }

        /// <summary>
        /// Gets or sets the users sub status within their status (e.g. Military, Civilian).
        /// </summary>
        public SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// Gets or sets the users NATO Rank.
        /// </summary>
        /// <remarks>
        /// Only used for views; controllers need to bind this to the <see cref="User.NatoRankTitle"/> property.
        /// </remarks>
        public int? RankId { get; set; }

        /// <summary>
        /// Gets or sets the users title.
        /// </summary>
        /// <remarks>
        /// Only used for views; controllers need to bind this to the <see cref="User.NatoRankTitle"/> property.
        /// </remarks>
        public int? TitleId { get; set; }

        /// <summary>
        /// Gets or sets the users NATO Grade.
        /// </summary>
        /// <remarks>
        /// Only used for views; controllers need to bind this to the <see cref="User.NatoRankTitle"/> property.
        /// </remarks>
        public int? NatoGradeId { get; set; }

        /// <summary>
        /// Gets or sets the last name of the user.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the ID of the users nationality.
        /// </summary>
        public int NationId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the users delegation.
        /// </summary>
        public int? DelegationId { get; set; }

        /// <summary>
        /// Gets or sets the organisation / company the user belongs to.
        /// </summary>
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the users job or position within their organisation.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets the users email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets an additional email address for the user.
        /// </summary>
        public string AdditionalEmail { get; set; }

        /// <summary>
        /// Gets or sets the users NSN or DSN number.
        /// </summary>
        public string NsnDsn { get; set; }

        /// <summary>
        /// Gets or sets the users phone number.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the users Fax number.
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// Gets or sets the 1st line of the users address.
        /// </summary>
        public string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or sets the 2nd line of the users address.
        /// </summary>
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or sets the 3rd line of the users address.
        /// </summary>
        public string AddressLine3 { get; set; }

        /// <summary>
        /// Gets or sets the city the users address is in.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the state/county of the users address.
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the ZIP/Post code of the users address.
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// Gets or sets the country of the users address.
        /// </summary>
        public int CountryId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the NATO organisation the user belongs to.
        /// </summary>
        public int? OrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="OfficeSymbol"/> the user uses.
        /// </summary>
        public int? OfficeSymbolId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the associated body the user is associated with.
        /// </summary>
        public int? AssociatedBodyId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the NATO Agency the request is for.
        /// </summary>
        public int? NatoAgencyId { get; set; }

        /// <summary>
        /// Gets or sets the reason the user is requesting access.
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the military service the user is identified by.
        /// </summary>
        public int? MilitaryServiceId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="MultinationalOrganisation"/> the user is requesting (if applicable).
        /// </summary>
        public int? MultinationalOrganisationId { get; set; }

        /// <summary>
        /// Casts an <see cref="Account"/> to an <see cref="AccessRequest"/>.
        /// </summary>
        /// <param name="account">Account to cast from.</param>
        public static explicit operator AccessRequest(Account account)
        {
            if (!account.AccountIsRequest())
            {
                throw new InvalidAccountStatusException(
                    $"Cannot cast to {nameof(AccessRequest)} when {nameof(Account)} is not a request.");
            }

            var accessRequest = new AccessRequest();
            accessRequest.SetUserProperties(account.User);

            accessRequest.GroupId = account.Group?.Id;
            accessRequest.UserType = account.Role;
            accessRequest.Reason = account.RequestReason;

            return accessRequest;
        }

        /// <summary>
        /// Creates an access request for when an existing user is requesting access to a new group.
        /// </summary>
        /// <param name="user">The user the request is for.</param>
        /// <param name="group">The group being joined.</param>
        /// <returns>Access request for the user / group.</returns>
        public static AccessRequest CreateAccessRequestForExistingUser(User user, Group group)
        {
            var accessRequest = new AccessRequest();
            accessRequest.SetUserProperties(user);

            accessRequest.GroupId = group.Id;

            return accessRequest;
        }

        /// <summary>
        /// Sets the properties related to <see cref="User"/>.
        /// </summary>
        /// <param name="user">The user to populate from.</param>
        private void SetUserProperties(User user)
        {
            Id = user.Id;
            RankTitleId = user.NatoRankTitle.Id;
            RankTitle = user.NatoRankTitle.Name;
            Nationality = user.Nationality.Name;
            Status = user.Status;
            SubStatus = user.SubStatus;
            LastName = user.LastName;
            FirstName = user.FirstName;
            NationId = user.Nationality.Id;
            DelegationId = user.Delegation?.Id;
            Organisation = user.Organisation;
            Position = user.Position;
            Email = user.Email;
            AdditionalEmail = user.AdditionalEmail;
            NsnDsn = user.NsnDsn;
            Phone = user.Phone;
            Fax = user.Fax;
            AddressLine1 = user.AddressLine1;
            AddressLine2 = user.AddressLine2;
            AddressLine3 = user.AddressLine3;
            City = user.City;
            State = user.State;
            ZipCode = user.ZipCode;
            CountryId = user.Country.Id;
            OrganisationId = user.OrganisationId;
            OfficeSymbolId = user.OfficeSymbol?.Id;
            AssociatedBodyId = user.AssociatedBody?.Id;
            NatoAgencyId = user.NatoAgency?.Id;
            MilitaryServiceId = user.MilitaryService?.Id;
            MultinationalOrganisationId = user.MultinationalOrganisation?.Id;
        }
    }
}
