using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.UpdateModal
{
    /// <summary>
    /// View model for updating an <see cref="RecordSectionHeader"/>.
    /// </summary>
    public class UpdateRecordSectionHeaderViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordSectionHeaderViewModel"/> class.
        /// </summary>
        /// <param name="recordSectionHeader">Header being updated.</param>
        public UpdateRecordSectionHeaderViewModel(RecordSectionHeader recordSectionHeader)
        {
            if (recordSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(recordSectionHeader));
            }

            Id = recordSectionHeader.Id;
            Name = recordSectionHeader.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordSectionHeaderViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateRecordSectionHeaderViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordSectionHeader"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name for the header.
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
