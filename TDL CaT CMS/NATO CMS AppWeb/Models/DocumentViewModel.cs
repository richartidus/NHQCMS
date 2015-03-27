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

        public bool IsGroupManager { get; set; }
        public bool IsFromOriginator { get; set; }



        public IEnumerable<RevisionViewModel> Revisions
        {
            get { return m_revisions; }
            set { m_revisions = value; }
        }
    }


}