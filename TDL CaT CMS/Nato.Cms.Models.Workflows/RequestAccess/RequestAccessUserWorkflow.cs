using Nato.Cms.App.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class RequestAccessUserWorkflow : IRequestAccessWorkflow
    {
        /// <summary>
        /// Validates the passed view model to make sure data is correct.
        /// </summary>
        /// <param name="model">View model to validate.</param>
        /// <returns>RequestAccessValidationResult containing the outcome of the validation.</returns>
        public RequestAccessValidationResult Validate(RequestAccessViewModel model)
        {
            var validationResult = new RequestAccessValidationResult();

            return validationResult;
        }
    }
}
