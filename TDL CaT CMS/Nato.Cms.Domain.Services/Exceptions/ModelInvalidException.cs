using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Nato.Cms.Domain.Services.Exceptions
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
        /// <param name="message">The message to create the exception with.</param>
        public ModelInvalidException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelInvalidException"/> class.
        /// </summary>
        /// <param name="message">The message to create the exception with.</param>
        /// <param name="exception">The inner exception to keep the stack trace.</param>
        public ModelInvalidException(string message, Exception exception)
            : base(message, exception)
        {
        }

        /// <summary>
        /// Gets or sets the errors relating to the model.
        /// </summary>
        public Dictionary<string, string> ModelErrors { get; set; } = new Dictionary<string, string>();
    }
}
