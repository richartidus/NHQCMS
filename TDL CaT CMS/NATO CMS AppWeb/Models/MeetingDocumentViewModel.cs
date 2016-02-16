using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class MeetingDocumentViewModel
    {
        /// <summary>
        /// The name of the document.
        /// </summary>
        public string DocumentTitle { get; set; }

        public IEnumerable<HeadingViewModel> Heading { get; set; }

        public bool Success { get; set; }

        public Meeting Meeting { get; set; }
    }
}
