using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Extensions.Documents
{
    /// <summary>
    /// Extension methods for <see cref="ImsDocumentActionType"/>.
    /// </summary>
    public static class ImsDocumentActionTypeExtensions
    {
        /// <summary>
        /// Returns the name of the action.
        /// </summary>
        /// <param name="actionType">The action type to get the name off.</param>
        /// <returns>The action type name.</returns>
        public static string GetName(this ImsDocumentActionType actionType)
        {
            var returnString = string.Empty;

            switch (actionType)
            {
                case ImsDocumentActionType.CommentPeriod:
                    returnString = "Comment Period";
                    break;

                case ImsDocumentActionType.UnderSilence:
                    returnString = "Silence Procedure";
                    break;

                case ImsDocumentActionType.None:
                    returnString = "No Action";
                    break;
            }

            return returnString;
        }
    }
}