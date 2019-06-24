using System;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="AssignNewUserContext"/>.
    /// </summary>
    public static class AssignNewUserContextExtensions
    {
        /// <summary>
        /// Method for determining if the context is a new global role.
        /// </summary>
        /// <param name="context">The context to check.</param>
        /// <returns>True if the context is a new global role.</returns>
        public static bool IsNewGlobalRole(this AssignNewUserContext context)
        {
            var returnResult = false;

            switch (context)
            {
                case AssignNewUserContext.NewDirector:
                case AssignNewUserContext.NewDeputyDirector:
                case AssignNewUserContext.NewNationalCoViceChairman:
                case AssignNewUserContext.NewDgims:
                case AssignNewUserContext.NewiHubPublisher:
                    returnResult = true;
                    break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for returning the global role of the context (if the context is a new global role, else throw <see cref="InvalidOperationException"/>).
        /// </summary>
        /// <param name="context">The context to get the global role from.</param>
        /// <returns>The global role for the context.</returns>
        public static GlobalRole ToGlobalRole(this AssignNewUserContext context)
        {
            var returnResult = default(GlobalRole);

            switch (context)
            {
                case AssignNewUserContext.NewDirector:
                    returnResult = GlobalRole.Director;
                    break;
                case AssignNewUserContext.NewDeputyDirector:
                    returnResult = GlobalRole.DeputyDirector;
                    break;
                case AssignNewUserContext.NewNationalCoViceChairman:
                    returnResult = GlobalRole.NationalCoViceChairman;
                    break;
                case AssignNewUserContext.NewDgims:
                    returnResult = GlobalRole.Dgims;
                    break;
                case AssignNewUserContext.NewiHubPublisher:
                    returnResult = GlobalRole.iHubPublishing;
                    break;
                default:
                    throw new InvalidOperationException($"{nameof(context)} is not a new global role.");
            }

            return returnResult;
        }
    }
}