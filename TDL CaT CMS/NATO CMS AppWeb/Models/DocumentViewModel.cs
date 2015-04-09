using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentViewModel
    {
        /// <summary>
        /// The Id relating to the actual document in the Database.
        /// </summary>
        public int FileRevisionId { get; set; }

        /// <summary>
        /// The Name of the Document.
        /// </summary>
        public string FileRevisionTitle { get; set; }

        /// <summary>
        /// The Group that the File Revision / Document belongs to.
        /// For example TDL CaT.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// The Type that the File Revision / Document belongs to.
        /// For Example, WorkingPaper or InformationPaper.
        /// </summary>
        public int DocumentTypeId { get; set; }
    }
}