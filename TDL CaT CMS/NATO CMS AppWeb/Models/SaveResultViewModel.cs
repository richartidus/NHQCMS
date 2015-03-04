namespace Nato.Cms.Models.Domain.ViewModels
{
    /// <summary>
    /// Used to display the status of an update (for example, a save process).
    /// </summary>
    public class SaveResultViewModel
    {
        /// <summary>
        /// Whether or not the given action was a success.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Used to store the Id of a saved object.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Contains the result of any <see cref="Exception"/> message.
        /// Typically this will be populated when the Success is false.
        /// </summary>
        public string ExceptionMessage { get; set; }
    }
}
