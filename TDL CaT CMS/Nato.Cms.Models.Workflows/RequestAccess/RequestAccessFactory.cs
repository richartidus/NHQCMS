using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Factory for getting the appropriate work flows for passed access requests.
    /// </summary>
    public static class RequestAccessFactory
    {
        /// <summary>
        /// Returns an appropriate work flow for the passed request access model.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static IRequestAccessWorkflow GetWorkflow(RequestAccessViewModel model)
        {
            var workflow = default(IRequestAccessWorkflow);

            switch (model.UserType)
            {
                case Account.Roles.User:
                    workflow = new RequestAccessUserWorkflow();
                    break;
            }

            return workflow;
        }
    }
}
