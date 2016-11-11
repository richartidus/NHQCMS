using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for interaction with the attendance of <see cref="User"/>s for
    /// a <see cref="Meeting"/>.
    /// </summary>
    public class MeetingAttendanceController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendanceController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public MeetingAttendanceController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Return the index page for viewing the attendance list.
        /// </summary>
        /// <param name="id">Id of the <see cref="Group"/> that the <see cref="Meeting"/> is for.</param>
        /// <returns>View for viewing the attendance list of a <see cref="Meeting"/>.</returns>
        [RequireInGroup("id", Filters.ResolverIdSource.GroupId)]
        public ActionResult Index(int id)
        {
            throw new NotImplementedException();
        }
    }
}