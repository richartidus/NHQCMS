using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.SearchTypeAheadEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.App.Web.Models.Ac322.NewAc322DocumentAttachmentModal
{
    /// <summary>
    /// View model for creating new <see cref="Ac322DocumentAttachment"/>.
    /// </summary>
    public class NewAc322DocumentAttachmentViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Ac322Document"/> that the attachment will be raised against.
        /// </summary>
        [Required]
        public int Ac322DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Group"/> to filter by.
        /// </summary>
        [DisplayName("Group")]
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets a list of <see cref="Group"/>s that a user can filter <see cref="Document"/>s by.
        /// </summary>
        public IEnumerable<SelectListItem> Groups { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentType"/> that will be filtered by.
        /// </summary>
        [DisplayName("Document Type")]
        public int? DocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets a list of <see cref="DocumentType"/>s that a user can filter <see cref="Document"/>s by.
        /// </summary>
        public IEnumerable<SelectListItem> DocumentTypes { get; set; }

        /// <summary>
        /// Gets or sets the search type ahead for the <see cref="Revision"/> that will be attached.
        /// </summary>
        [Required]
        [DisplayName("Revision")]
        public SearchTypeAheadEditorModel Revision { get; set; }
    }
}
