using System;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="ImsDocument"/>.
    /// </summary>
    public static class ImsDocumentExtensions
    {
        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is an Action Officer of the <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to check.</param>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is an Action Officer.</returns>
        public static bool IsActionOfficer(this ImsDocument imsDocument, User user)
        {
            var returnResult = false;

            if (imsDocument != null && 
                imsDocument.ActionOfficers != null &&
                user != null)
            {
                returnResult = imsDocument.ActionOfficers.Select(officer => officer.Id).Contains(user.Id);
            }
            else if (imsDocument == null)
            {
                throw new ArgumentNullException(nameof(imsDocument), "Cannot be null.");
            }
            else if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Cannot be null.");
            }
            else if (imsDocument.ActionOfficers == null)
            {
                throw new ArgumentNullException(nameof(imsDocument.ActionOfficers), "Cannot be null.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for checkign to see if the given <see cref="User"/> is the originator of the <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to check.</param>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the given <see cref="User"/> is the originator.</returns>
        public static bool IsOriginator(this ImsDocument imsDocument, User user)
        {
            var returnResult = false;

            if (imsDocument != null &&
                user != null)
            {
                returnResult = imsDocument.OriginatingUser.Id == user.Id;
            }
            else if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Cannot be null.");
            }
            else
            {
                throw new ArgumentNullException(nameof(imsDocument), "Cannot be null.");
            }

            return returnResult;
        }
    }
}
