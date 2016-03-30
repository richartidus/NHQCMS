using System;
using System.Web.Security;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.UserService.AspNet
{
    /// <summary>
    /// Methods for working with user accounts within SharePoint/Extranet Collaboration Manager/ASP.NET Membership.
    /// </summary>
    public static class MembershipUserHelper
    {
        /// <summary>
        /// Creates a new user in ASP.NET Membership (incl. SharePoint & Extranet) using an existing user from the CMS database.
        /// </summary>
        /// <returns>MembershipUser object representing the new user.</returns>
        public static MembershipUser CreateUser(
            User cmsUser,
            string password,
            GenericRepository<User> userRepository,
            IMembershipService membershipService,
            IProfileService profileService)
        {
            var membershipUser = CreateMembershipUser(password, cmsUser, membershipService, profileService);

            if (membershipUser.ProviderUserKey != null)
            {
                cmsUser.AspNetMembershipId = new Guid(membershipUser.ProviderUserKey.ToString());
                userRepository.Save(cmsUser);
            }
            else
            {
                membershipService.DeleteUser(cmsUser.Email);
                throw new MembershipCreateUserException("Provider user key was not set.");
            }

            return membershipUser;
        }

        /// <summary>
        /// Creates a new user in the ASP.NET Membership database, used by SharePoint/Extranet Collaboration Manager.
        /// </summary>
        /// <param name="password">The password the user will use to log in.</param>
        /// <param name="model">The User model of the user.</param>
        /// <param name="membershipService">The MembershipService to use for working with ASP.NET Membership.</param>
        /// <param name="profileService">The service to use to work with ASP.NET profiles.</param>
        /// <returns>MembershipUser of the new user, or null on creation failure.</returns>
        public static MembershipUser CreateMembershipUser(
            string password,
            User model,
            IMembershipService membershipService,
            IProfileService profileService)
        {
            var membershipUser = membershipService.CreateUser(model.Email, password, model.Email);

            var profile = profileService.GetUserProfile(model.Email);
            profile.FirstName = model.FirstName;
            profile.LastName = model.LastName;
            profile.CompanyName = model.Organisation;
            profile.JobTitle = model.Position;
            profile.PhoneNumber = model.Phone;
            profile.Save();

            return membershipUser;
        }
    }
}
