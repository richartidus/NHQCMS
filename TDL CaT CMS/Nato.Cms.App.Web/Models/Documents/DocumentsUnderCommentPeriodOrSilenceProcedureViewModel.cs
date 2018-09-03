using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Main view model for viwing all documents under a comment period or silence procedure.
    /// </summary>
    public class DocumentsUnderCommentPeriodOrSilenceProcedureViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentsUnderCommentPeriodOrSilenceProcedureViewModel"/> class.
        /// </summary>
        public DocumentsUnderCommentPeriodOrSilenceProcedureViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the documents under a comment period or silence procedure.
        /// </summary>
        public IEnumerable<DocumentUnderCommentOrSilenceDisplayViewModel> TableModels { get; set; }
    }
}