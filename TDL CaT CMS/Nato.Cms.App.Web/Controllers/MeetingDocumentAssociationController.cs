using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for the association of <see cref="Document"/> entities that have not been assigned
    /// to previous <see cref="Meeting"/>s.
    /// </summary>
    public class MeetingDocumentAssociationController : DocumentsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentAssociationController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        /// <param name="mailHandler">Service to use for sending emails.</param>
        /// <param name="urlService">Service to use for creating URLs to the system.</param>
        /// <param name="notificationService">Service to use for creating notifications.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="groupLogoService">Service to use when working with group logos.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public MeetingDocumentAssociationController(
             ILogger logger,
            UnitOfWork unitOfWork,
            IMailHandler mailHandler,
            IUrlService urlService,
            INotificationService notificationService,
            IImsHeaderLogoFileService imsHeaderLogoService,
            IGroupLogoService groupLogoService,
            IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork, mailHandler, urlService, notificationService, imsHeaderLogoService, groupLogoService, documentRevisionService)
        {
        }
    }
}