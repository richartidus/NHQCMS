using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Workflows.Documents.Exceptions
{
    /// <summary>
    /// Exception thrown when attempting to publish an <see cref="Ac322Document"/> that has a draft
    /// <see cref="ImsHeaderLogo"/>.
    /// </summary>
    [Serializable]
    public class PublishDraftHeaderLogoException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PublishDraftHeaderLogoException"/> class.
        /// </summary>
        /// <param name="documentWithDraftHeaderLogo">
        /// <see cref="Ac322Document"/> that attempted to be published with a draft <see cref="ImsHeaderLogo"/>.
        /// </param>
        public PublishDraftHeaderLogoException(Ac322Document documentWithDraftHeaderLogo)
            : base($"{documentWithDraftHeaderLogo.DocumentNumber} (ID: {documentWithDraftHeaderLogo.Id}) cannot be" +
                   $" published when using the draft header logo {documentWithDraftHeaderLogo.HeaderLogo.DisplayName}" +
                   $" (ID: {documentWithDraftHeaderLogo.HeaderLogo.Id}).")
        {
            DocumentWithDraftHeaderLogo = documentWithDraftHeaderLogo;
        }

        /// <summary>
        /// Gets the <see cref="Ac322Document"/> that attempted to be published with a draft
        /// <see cref="ImsHeaderLogo"/>.
        /// </summary>
        public Ac322Document DocumentWithDraftHeaderLogo { get; private set; }
    }
}
