using System;
using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.App.Web.Models.Documents;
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

        /// <summary>
        /// The Id relating to the actual document in the Database.
        /// </summary>
        public int FileRevisionId { get; set; }

        /// <summary>
        /// The Name of the Document.
        /// </summary>
        public string FileRevisionTitle { get; set; }


        public bool IsGroupManager { get; set; }
        public bool IsFromOriginator { get; set; }



        public IEnumerable<RevisionViewModel> Revisions
        {
            get { return m_revisions; }
            set { m_revisions = value; }
        }

        /// <summary>
        /// The details of a draft document (or null if the document contains no draft copy).
        /// </summary>
        public DocumentsDraftViewModel Draft { get; set; }
    }


}