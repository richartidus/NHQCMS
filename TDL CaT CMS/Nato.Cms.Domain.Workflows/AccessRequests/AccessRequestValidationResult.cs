using System.Collections.Generic;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Represents the results of a Request Access validation.
    /// </summary>
    public class AccessRequestValidationResult
    {
        /// <summary>
        /// Member variable for <see cref="GlobalErrors"/>.
        /// </summary>
        private List<string> _globalErrors;

        /// <summary>
        /// Member variable for <see cref="InvalidFields"/>.
        /// </summary>
        private Dictionary<string, string> _invalidFields;

        /// <summary>
        /// Member variable for <see cref="IsValid"/>.
        /// </summary>
        private bool _isValid;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidationResult"/> class.
        /// </summary>
        public AccessRequestValidationResult()
        {
            _isValid = true;
            _globalErrors = new List<string>();
            _invalidFields = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets a value indicating whether whether the result of the validation is valid or invalid.
        /// </summary>
        public bool IsValid
        {
            get { return _isValid; }
        }

        /// <summary>
        /// Gets errors that apply to all fields.
        /// </summary>
        public List<string> GlobalErrors
        {
            get { return _globalErrors; }
        }

        /// <summary>
        /// Gets errors that apply to a particular field.
        /// </summary>
        public Dictionary<string, string> InvalidFields
        {
            get { return _invalidFields; }
        }

        /// <summary>
        /// Adds an error message to a field and marks the result as invalid.
        /// </summary>
        /// <param name="field">Key of the field to add the error to.</param>
        /// <param name="error">The error message for the field.</param>
        public void AddFieldError(string field, string error)
        {
            _isValid = false;
            _invalidFields.Add(field, error);
        }

        /// <summary>
        /// Adds an error message for the whole result (e.g. not tied to a specific field) and marks the result as invalid.
        /// </summary>
        /// <param name="error">Error message to add to the result.</param>
        public void AddGlobalError(string error)
        {
            _isValid = false;
            _globalErrors.Add(error);
        }
    }
}
