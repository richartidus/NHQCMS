using System;
using System.Runtime.Serialization;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Exception thrown when no user type is specified in a RequestAccessViewModel.
    /// </summary>
    [Serializable]
    public class NoUserTypeException : Exception
    {
        public NoUserTypeException() { }
        public NoUserTypeException(string message) : base(message) { }
        public NoUserTypeException(string message, Exception inner) : base(message, inner) { }
        protected NoUserTypeException(
          SerializationInfo info,
          StreamingContext context)
            : base(info, context) { }
    }

    /// <summary>
    /// Factory for getting the appropriate work flows for passed access requests.
    /// </summary>
    public static class RequestAccessFactory
    {
        /// <summary>
        /// Returns an appropriate work flow for the passed request access model.
        /// </summary>
        /// <param name="model">The RequestAccessViewModel to get the work flow for.</param>
        /// <returns>Work flow for the passed model.</returns>
        public static IRequestAccessWorkflow GetWorkflow(IAccessRequest model)
        {
            var workflow = default(IRequestAccessWorkflow);

            switch (model.UserType)
            {
                case Account.Roles.User:
                    workflow = new RequestAccessUserWorkflow();
                    break;
                default:
                    throw new NoUserTypeException("User type is required.");
            }

            return workflow;
        }
    }
}
