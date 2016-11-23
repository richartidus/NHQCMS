using System;
using System.Web.Security;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;

namespace Nato.Cms.Domain.Services.UserService.AspNet
{
    /// <summary>
    /// Methods for working with user accounts within SharePoint/Extranet Collaboration Manager/ASP.NET Membership.
    /// </summary>
    public class MembershipUserHelper
    {
        /// <summary>
        /// Repository to use for accessing <see cref="User"/> objects.
        /// </summary>
        private GenericRepository<User> _userRepository;

        /// <summary>
        /// Service to use when interacting with <see cref="MembershipUser"/>.
        /// </summary>
        private IMembershipService _membershipService;

        /// <summary>
        /// CMS <see cref="User"/> to create the membership user for.
        /// </summary>
        private User _cmsUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="MembershipUserHelper"/> class.
        /// </summary>
        /// <param name="userRepository">Repository to use for accessing <see cref="User"/> objects.</param>
        /// <param name="membershipService">Service to use when interacting with <see cref="MembershipUser"/>.</param>
        /// <param name="user">CMS <see cref="User"/> to create the membership user for.</param>
        public MembershipUserHelper(
            GenericRepository<User> userRepository,
            IMembershipService membershipService,
            User user)
        {
            _userRepository = userRepository;
            _membershipService = membershipService;
            _cmsUser = user;
        }

        /// <summary>
        /// Creates a new user in ASP.NET Membership (incl. SharePoint and Extranet) using an existing user from the CMS database.
        /// </summary>
        /// <param name="password">Password for the new users login.</param>
        /// <returns>MembershipUser object representing the new user.</returns>
        public MembershipUser CreateUser(string password)
        {
            var membershipUser = _membershipService.CreateUser(_cmsUser.Email, password, _cmsUser.Email);

            if (membershipUser.ProviderUserKey != null)
            {
                _cmsUser.AspNetMembershipId = new Guid(membershipUser.ProviderUserKey.ToString());
                _userRepository.Save(_cmsUser);
                ClearCreationToken();
            }
            else
            {
                _membershipService.DeleteUser(_cmsUser.Email);
                throw new MembershipCreateUserException($"Provider user key for new user '{_cmsUser.Email}' was not set.");
            }

            return membershipUser;
        }

        /// <summary>
        /// Assocaites an existing user in ASP.NET Membership (incl. SharePoint and Extranet) to an existing user from the CMS database.
        /// </summary>
        /// <returns>MembershipUser object representing the existing user.</returns>
        public MembershipUser AssociateToExistingUser()
        {
            var membershipUser = _membershipService.GetUser(_cmsUser.Email);

            if (membershipUser.ProviderUserKey != null)
            {
                _cmsUser.AspNetMembershipId = new Guid(membershipUser.ProviderUserKey.ToString());
                _userRepository.Save(_cmsUser);
                ClearCreationToken();
            }
            else
            {
                throw new MembershipCreateUserException($"Provider user key for existing user '{_cmsUser.Email}' was not set.");
            }

            return membershipUser;
        }

        /// <summary>
        /// Removes the users creation token so an account can no longer be created using it and saves user changes.
        /// </summary>
        private void ClearCreationToken()
        {
            _cmsUser.CreationToken = null;
            _userRepository.Save(_cmsUser);
        }
    }
}
