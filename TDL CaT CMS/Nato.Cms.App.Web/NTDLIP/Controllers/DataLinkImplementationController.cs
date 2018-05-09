using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    /// <summary>
    /// Controller for the management of data link implementations.
    /// </summary>
    public class DataLinkImplementationController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkImplementationController"/> class.
        /// </summary>
        /// <param name="logger">The logger for the <see cref="DataLinkImplementationController"/>.</param>
        /// <param name="unitOfWork">The unitOfWork for the <see cref="DataLinkImplementationController"/>.</param>
        public DataLinkImplementationController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }
    }
}