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
        private List<string> m_globalErrors;

        /// <summary>
        /// Member variable for <see cref="InvalidFields"/>.
        /// </summary>
        private Dictionary<string, string> m_invalidFields;

        /// <summary>
        /// Member variable for <see cref="IsValid"/>.
        /// </summary>
        private bool m_isValid;

        /// <summary>
        /// Creates a new request validation result. Object is created assuming the result was valid.
        /// </summary>
        public AccessRequestValidationResult()
        {
            m_isValid = true;
            m_globalErrors = new List<string>();
            m_invalidFields = new Dictionary<string, string>();
        }

        /// <summary>
        /// Whether the result of the validation is valid or invalid.
        /// </summary>
        public bool IsValid
        {
            get { return m_isValid; }
        }

        /// <summary>
        /// Errors that apply to all fields.
        /// </summary>
        public List<string> GlobalErrors
        {
            get { return m_globalErrors; }
        }

        /// <summary>
        /// Errors that apply to a particular field.
        /// </summary>
        public Dictionary<string, string> InvalidFields
        {
            get { return m_invalidFields; }
        }

        /// <summary>
        /// Adds an error message to a field and marks the result as invalid.
        /// </summary>
        /// <param name="field">Key of the field to add the error to.</param>
        /// <param name="error">The error message for the field.</param>
        public void AddFieldError(string field, string error)
        {
            m_isValid = false;
            m_invalidFields.Add(field, error);
        }

        /// <summary>
        /// Adds an error message for the whole result (e.g. not tied to a specific field) and marks the result as invalid.
        /// </summary>
        /// <param name="error">Error message to add to the result.</param>
        public void AddGlobalError(string error)
        {
            m_isValid = false;
            m_globalErrors.Add(error);
        }
    }
}
