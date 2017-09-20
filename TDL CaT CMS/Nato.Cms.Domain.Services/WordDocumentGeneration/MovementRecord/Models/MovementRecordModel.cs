using System;
using System.Collections.Generic;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models
{
    /// <summary>
    /// Model that represents a movement record.
    /// </summary>
    public class MovementRecordModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MovementRecordModel"/> class.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> of the <see cref="MovementRecordModel"/>.</param>
        public MovementRecordModel(Meeting meeting)
        {
            if (meeting == null)
            {
                throw new ArgumentNullException(nameof(meeting), "Meeting cannot be null.");
            }

            DocumentTitle = $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting Change Proposal Movement Record";
            Meeting = meeting;
        }

        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        public string DocumentTitle { get; set; }

        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/>.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets Single Document Change Proposals collection.
        /// </summary>
        public List<MovementRecordSingleLinkModel> SingleLinks { get; set; }
            = new List<MovementRecordSingleLinkModel>();

        /// <summary>
        /// Gets or sets Multi Document Change Proposals collection.
        /// </summary>
        public List<MovementRecordMultiLinkModel> MultiLinks { get; set; }
            = new List<MovementRecordMultiLinkModel>();
    }
}
