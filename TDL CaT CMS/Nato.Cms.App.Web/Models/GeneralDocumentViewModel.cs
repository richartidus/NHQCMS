using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for <see cref="GeneralDocument"/>.
    /// </summary>
    public class GeneralDocumentViewModel : DocumentViewModel
    {
        /// <summary>
        /// Gets or sets the date of the <see cref="GeneralDocument"/>.
        /// </summary>
        public DateTimeOffset DateOfDocument { get; set; }
    }
}