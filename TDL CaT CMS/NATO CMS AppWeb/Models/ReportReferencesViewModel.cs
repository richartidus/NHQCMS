namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// This View-Model is used when transferring data from one model to another.
    /// Specifically, An Agenda Meeting to a Meeting Report.
    /// 
    /// This View model is contained within the <see cref="AgendaItemViewModel"/>.
    /// </summary>
    public class ReportReferencesViewModel
    {
        public int Id { get; set; }

        /// <summary>
        /// The order that the Report Reference should be in.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// The Id of the document that is being referenced.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// The Id of the Agenda that the Reference belongs to.
        /// </summary>
        public int AgendaId { get; set; }

        /// <summary>
        /// The DocumentType (working paper etc) is being stored because access to the type is needed,
        /// but this cannot be access through <see cref="Document"/>.
        /// </summary>
        public int DocumentTypeId { get; set; }

        public int MeetingId { get; set; }

        /// <summary>
        /// The Document.
        /// </summary>
        public int RevisionId { get; set; }

        public string Group { get; set; }

        public string Type { get; set; }

        public string RevisionName { get; set; }

        public bool IsDeleted { get; set; }
    }
}
