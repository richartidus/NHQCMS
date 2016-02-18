using System;
using System.IO;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Interface that classes that create templates must implement.
    /// </summary>
    public interface ITemplateCreator : IDisposable
    {
        /// <summary>
        /// Gets a stream containing a generated template file.
        /// </summary>
        /// <returns>Stream containing generated template file.</returns>
        Stream GenerateStream();
    }
}
