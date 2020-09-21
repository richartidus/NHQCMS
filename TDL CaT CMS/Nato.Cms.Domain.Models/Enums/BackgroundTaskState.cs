using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Enum representing the state of a background task
    /// </summary>
    public enum BackgroundTaskState
    {
        /// <summary>
        /// The background process is still in progress
        /// </summary>
        [Display(Name = "In Progress")]
        InProgress,

        /// <summary>
        /// The background process is waiting for input
        /// </summary>
        [Display(Name = "Waiting for Input")]
        Waiting,

        /// <summary>
        /// The background process has completed
        /// </summary>
        [Display(Name = "Completed")]
        Completed
    }
}
