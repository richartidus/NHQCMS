using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.NewModal
{
    /// <summary>
    /// View model for creating new <see cref="RecordSectionHeader"/>.
    /// </summary>
    public class NewRecordSectionHeaderViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Record"/> that the header will be created on.
        /// </summary>
        [Required]
        public int RecordId { get; set; }

        /// <summary>
        /// Gets or sets the name of the new header.
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
