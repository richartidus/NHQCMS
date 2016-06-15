using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Models.IMS
{
    /// <summary>
    /// Details to use when generating a new <see cref="McmDocument"/>.
    /// </summary>
    public class NewMcmDocumentDetails : DocumentModel
    {
        /// <summary>
        /// Gets or sets the action officers.
        /// </summary>
        public ICollection<User> ActionOfficers { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> creating the document.
        /// </summary>
        public User DocumentCreator { get; set; }

        /// <summary>
        /// Gets the document number to use.
        /// </summary>
        /// <remarks>
        /// MCM document numbers are generated from the <see cref="SequenceNumber"/> and
        /// <see cref="Year"/> properties, using the format "MCM-[Sequence Number (4 digits)]-[Year]".
        /// </remarks>
        public string DocumentNumber => $"MCM-{SequenceNumber.ToString("0000")}-{Year}";

        /// <summary>
        /// Gets or sets a value indicating whether French translation is required.
        /// </summary>
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets or sets remarks made by the originator.
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Sets the sequence number part of the <see cref="DocumentNumber"/>.
        /// </summary>
        public int SequenceNumber { private get; set; }

        /// <summary>
        /// Gets or sets the TTE number of the document.
        /// </summary>
        public int? TteNumber { get; set; }

        /// <summary>
        /// Sets the year of the document.
        /// </summary>
        public int Year { private get; set; }
    }
}
