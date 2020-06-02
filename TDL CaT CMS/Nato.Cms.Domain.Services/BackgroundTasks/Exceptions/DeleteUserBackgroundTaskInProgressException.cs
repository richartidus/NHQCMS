using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using System;
using System.Collections.Generic;
namespace Nato.Cms.Domain.Services.BackgroundTasks.Exceptions
{
    /// <summary>
    /// Exception thrown when a <see cref="DeleteUserBackgroundTask"/> for a <see cref="User"/> pending deletion already exists.
    /// </summary>
    public class DeleteUserBackgroundTaskInProgressException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserBackgroundTaskInProgressException"/> class.
        /// </summary>
        /// <param name="message">Error message for the exception.</param>
        public DeleteUserBackgroundTaskInProgressException(string message)
            : base(message)
        {
        }
    }
}
