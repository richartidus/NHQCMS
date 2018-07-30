using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="ImsDocument"/>.
    /// </summary>
    public static class ImsDocumentExtensions
    {
        /// <summary>
        /// Method for determining if the <see cref="ImsDocument"/> is open for <see cref="DocumentActionComment"/>.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to get the comment status for.</param>
        /// <returns>True or false.</returns>
        public static bool IsOpenForComments(this ImsDocument imsDocument)
        {
            var returnResult = false;

            if (imsDocument != null)
            {
                if (imsDocument.ActionType != ImsDocumentActionType.None
                && imsDocument.EndOfCommentOrSilence > DateTime.UtcNow)
                {
                    returnResult = true;
                }
            }
            else
            {
                throw new ArgumentNullException(nameof(imsDocument), "Cannot be null");
            }

            return returnResult;
        }
    }
}