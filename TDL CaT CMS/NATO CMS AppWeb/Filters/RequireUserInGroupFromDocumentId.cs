using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.SharePoint.Client.Sharing;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    public class RequireUserInGroupFromDocumentId:AuthorizeAttribute
    {

        public string DocumentIdProperty { get; set; }


        public RequireUserInGroupFromDocumentId(string documentIdProperty)
        {
            DocumentIdProperty = documentIdProperty;
        }


        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var documentId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(DocumentIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var documentRepository = kernel.Get<GenericRepository<Document>>();

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<GenericRepository<User>>(), kernel.Get<GenericRepository<Account>>());
            var document = documentRepository.Get(documentId);

            if (!currentUser.IsActiveInGroup(document.SubmittedTo()))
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