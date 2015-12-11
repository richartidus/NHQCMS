using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Model with values to use when creating a new Working Paper.
    /// </summary>
    public class DocumentModel
    {
        /// <summary>
        /// Member variable behind Property <see cref="Title"/>
        /// </summary>
        private string m_title;

        /// <summary>
        /// The Title of the new AC3322 Document.
        /// </summary>
        public string Title
        {
            get
            {
                return m_title;
            }
            set
            {
                m_title = value.Trim();
            }
        }

        /// <summary>
        /// The classification of the Working Paper.
        /// </summary>
        public Classification Classification { get; set; }

        /// <summary>
        /// The releasability of the Working Paper.
        /// </summary>
        public Releasability Releasability { get; set; }

        /// <summary>
        /// The meeting the Working Paper belongs to.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// The owner of the Working Paper.
        /// </summary>
        public User Author { get; set; }

        /// <summary>
        /// The type of document to create (Spreadsheet, Document etc.)
        /// </summary>
        public TemplateType? TemplateType { get; set; }
    }
}
