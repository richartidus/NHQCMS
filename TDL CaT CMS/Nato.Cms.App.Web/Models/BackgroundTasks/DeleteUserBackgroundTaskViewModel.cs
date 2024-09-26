using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.BackgroundTasks
{
    /// <summary>
    /// View model used when displaying a <see cref="UserBackgroundTask"/>.
    /// </summary>
    public class DeleteUserBackgroundTaskViewModel
    {
        /// <summary>
        /// Gets or sets the Background Task State.
        /// </summary>
        public BackgroundTaskState BackgroundTaskState { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the <see cref="User"/> initiating <see cref="UserBackgroundTask"/>.
        /// </summary>
        public int OriginatorId { get; set; }

        /// <summary>
        /// Gets or sets the display name of the <see cref="User"/> initiating <see cref="UserBackgroundTask"/>.
        /// </summary>
        public string OriginatorDisplayName { get; set; }

        /// <summary>
        /// Gets or sets the email address of the <see cref="User"/> initiating <see cref="UserBackgroundTask"/>.
        /// </summary>
        public string OriginatorEmail { get; set; }
    }
}