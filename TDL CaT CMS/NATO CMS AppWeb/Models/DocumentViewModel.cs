using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public abstract class DocumentViewModel
    {
        private IEnumerable<RevisionViewModel> m_revisions = new List<RevisionViewModel>();


        public int Id { get; set; }
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }
        public string Title { get; set; }
        [DisplayName("Security Classification")]
        public string SecurityClassification { get; set; }
        public string Releasability { get; set; }

        public IEnumerable<RevisionViewModel> Revisions
        {
            get { return m_revisions; }
            set { m_revisions = value; }
        }
    }

    public class ChangeProposalViewModel : DocumentViewModel
    {
        private IEnumerable<CommentSheetViewModel> m_comments = new List<CommentSheetViewModel>();
        private IEnumerable<MovementViewModel> m_movements = new List<MovementViewModel>();

        [DisplayName("CI")]        
        public string ConfigurationItem { get; set; }
        [DisplayName("CIR")]
        public bool CoOrdinatedImplementationRequired { get; set; }
        [DisplayName("NED")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? NatoEffectiveDate { get; set; }

        public IEnumerable<CommentSheetViewModel> Comments
        {
            get { return m_comments; }
            set { m_comments = value; }
        }

        public MultiDocumentViewModel MultiDocumentGroup { get; set; }

        public IEnumerable<MovementViewModel> Movements
        {
            get { return m_movements; }
            set { m_movements = value; }
        }
    }

    public class MultiDocumentViewModel
    {
        private IEnumerable<CommentSheetViewModel> m_comments = new List<CommentSheetViewModel>();
        private IEnumerable<MultiDocumentComponentsViewModel> m_components = new List<MultiDocumentComponentsViewModel>();

        public IEnumerable<CommentSheetViewModel> Comments
        {
            get { return m_comments; }
            set { m_comments = value; }
        }

        public IEnumerable<MultiDocumentComponentsViewModel> Components
        {
            get { return m_components; }
            set { m_components = value; }
        }
    }

    public class MultiDocumentComponentsViewModel
    {
        public int Id { get; set; }
        public string ChangeProposalNumberLongNumber { get; set; }
    }

    public class MovementViewModel
    {
        public int Id { get; set; }
        public string Section { get; set; }
        public int Meeting { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime Date { get; set; }    
    }

    public class PaperViewModel
    {
        public string Type { get; set; }
    }

    public class RevisionViewModel
    {
        public int Id { get; set; }
        [DisplayName("Revision Number")]
        public int RevisionNumber { get; set; }
        [DisplayName("Meeting")]
        public int MeetingNumber { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? Date { get; set; }
        [DisplayName("Electronic Copy")]
        public string FileName { get; set; }
        public int? FileId { get; set; }
    }
}