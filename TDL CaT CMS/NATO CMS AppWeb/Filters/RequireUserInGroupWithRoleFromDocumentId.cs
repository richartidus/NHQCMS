using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    public class RequireUserInGroupWithRoleFromDocumentId:AuthorizeAttribute
    {

        public string DocumentIdProperty { get; set; }

        public Account.Roles Role { get; set; }


        public RequireUserInGroupWithRoleFromDocumentId(string documentIdProperty,Account.Roles role)
        {
            DocumentIdProperty = documentIdProperty;
            Role = role;
        }


        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var documentId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(DocumentIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var documentRepository = kernel.Get<GenericRepository<Document>>();

            var currentUser = SystemUser.GetCurrentUser(
                kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<UnitOfWork>());
            var document = documentRepository.Get(documentId);

            if (!currentUser.IsActiveInGroupWithRole(document.SubmittedTo(),Role))
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You are not a member of the required group or do not have the correct role."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}