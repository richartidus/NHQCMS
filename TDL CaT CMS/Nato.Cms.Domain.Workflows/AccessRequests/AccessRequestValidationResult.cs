using System.Collections.Generic;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Represents the results of a Request Access validation.
    /// </summary>
    public class AccessRequestValidationResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidationResult"/> class.
        /// </summary>
        public AccessRequestValidationResult()
        {
            IsValid = true;
            GlobalErrors = new List<string>();
            InvalidFields = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets a value indicating whether the result of the validation is valid or invalid.
        /// </summary>
        public bool IsValid { get; private set; }

        /// <summary>
        /// Gets errors that apply to all fields.
        /// </summary>
        public List<string> GlobalErrors { get; }

        /// <summary>
        /// Gets errors that apply to a particular field.
        /// </summary>
        public Dictionary<string, string> InvalidFields { get; }

        /// <summary>
        /// Adds an error message to a field and marks the result as invalid.
        /// </summary>
        /// <param name="field">Key of the field to add the error to.</param>
        /// <param name="error">The error message for the field.</param>
        public void AddFieldError(string field, string error)
        {
            IsValid = false;
            InvalidFields.Add(field, error);
        }

        /// <summary>
        /// Adds an error message for the whole result (e.g. not tied to a specific field) and marks the result as invalid.
        /// </summary>
        /// <param name="error">Error message to add to the result.</param>
        public void AddGlobalError(string error)
        {
            IsValid = false;
            GlobalErrors.Add(error);
        }
    }
}
