using System;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Model with values to use when creating a new Working Paper.
    /// </summary>
    public class WorkingPaperModel
    {
        /// <summary>
        /// The classification of the Working Paper.
        /// </summary>
        public Classification Classification { get; set; }

        /// <summary>
        /// The releasability of the Working Paper.
        /// </summary>
        public Releasability Releasability { get; set; }

        /// <summary>
        /// The Working Paper's document date.
        /// </summary>
        public DateTime DocumentDate { get; set; }

        /// <summary>
        /// The Document Number of the Working Paper.
        /// </summary>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// The title of the Working Paper.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// The meeting the Working Paper belongs to.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// The revision of the Working Paper.
        /// </summary>
        public int Revision { get; set; }

        /// <summary>
        /// The owner of the Working Paper.
        /// </summary>
        public DocumentOwner Originator { get; set; }
    }
}
