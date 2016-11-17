using System;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// An exception representing when a model is in an incorrect state.
    /// </summary>
    public class ModelInvalidException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInvalidException"/> class.
        /// </summary>
        public ModelInvalidException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInvalidException"/> class.
        /// </summary>
        /// <param name="modelErrors">The model errors that the exception is being raised for.</param>
        public ModelInvalidException(Dictionary<string, string> modelErrors)
        {
            ModelErrors = modelErrors;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInvalidException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="modelErrors">The model errors that the exception is being raised for.</param>
        public ModelInvalidException(Dictionary<string, string> modelErrors, string message)
            : base(message)
        {
            ModelErrors = modelErrors;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInvalidException"/> class.
        /// </summary>
        /// <param name="key">The key of the model error.</param>
        /// <param name="value">The value of the model error message.</param>
        public ModelInvalidException(string key, string value)
        {
            ModelErrors = new Dictionary<string, string>()
            {
                { key, value }
            };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInvalidException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="exception">The inner exception to keep the stack trace.</param>
        /// <param name="modelErrors">The model errors that the exception is being raised for.</param>
        public ModelInvalidException(Dictionary<string, string> modelErrors, string message, Exception exception)
            : base(message, exception)
        {
            ModelErrors = modelErrors;
        }

        /// <summary>
        /// Gets or sets the errors relating to the model.
        /// </summary>
        public Dictionary<string, string> ModelErrors { get; private set; } = new Dictionary<string, string>();
    }
}
