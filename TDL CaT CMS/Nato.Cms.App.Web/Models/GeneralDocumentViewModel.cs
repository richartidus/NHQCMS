using System;
using System.ComponentModel.DataAnnotations;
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
        [Display(Name = "Date Of Document")]
        public DateTimeOffset DateOfDocument { get; set; }
    }
}