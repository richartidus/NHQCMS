using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Implementors of this interface can build a view model for a document
    /// </summary>
    internal interface IDocumentViewModelBuilder
    {
        /// <summary>
        /// Name of the view the model is for
        /// </summary>
        string ViewName { get; }

        /// <summary>
        /// Builds a view model using the supplied document
        /// </summary>
        /// <param name="document">Document to build view model</param>
        DocumentViewModel Build(
            Document document,
            Cms.Models.Domain.User user,
            ClientContext sharePointContext,
            IMembershipService membershipService,
            IProfileService profileService,
            UnitOfWork unitOfWork,
            ILogger logger);
    }
}
