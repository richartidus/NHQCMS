using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Creates view models for Comment Sheet documents.
    /// </summary>
    public class CommentSheetDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Gets the name of the view for a Comment Sheet document.
        /// </summary>
        public override string ViewName
        {
            get { return "CommentSheet"; }
        }

        /// <summary>
        /// The comment sheet the view is for (casts the document from the base model to a CommentSheet).
        /// </summary>
        private CommentSheet m_commentSheet { get { return m_Document as CommentSheet; } }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated view model for the document this builder is for.</returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new CommentSheetViewModel();
        }

        /// <summary>
        /// Gets the document number for the comment sheet.
        /// </summary>
        /// <returns></returns>
        public override string GetDocumentNumber()
        {
            return m_commentSheet.DocumentNumberBase;
        }

        /// <summary>
        /// Not used, but has to be overridden.
        /// </summary>
        public override void AddConcretePropertiesToViewModel() { }
    }
}