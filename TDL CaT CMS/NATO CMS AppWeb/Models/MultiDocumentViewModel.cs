using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class MultiDocumentViewModel
    {
        private IEnumerable<CommentSheetViewModel> m_comments = new List<CommentSheetViewModel>();

        private IEnumerable<MultiDocumentComponentsViewModel> m_components =
            new List<MultiDocumentComponentsViewModel>();

        /// <summary>
        /// The database ID of the multi document group.
        /// </summary>
        public int Id { get; set; }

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
}
