using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class MovementRecordCommentSheetViewModel
    {
        /// <summary>
        /// File name of the Comment Sheet e.g. SL-1159-5516-USA-M54-R0-ACO-C-M55.doc.
        /// </summary>
        public string DocumentFileName { get; set; }

        /// <summary>
        /// The hyper link to the document in SharePoint.
        /// </summary>
        public string DocumentURL { get; set; }
    }
}