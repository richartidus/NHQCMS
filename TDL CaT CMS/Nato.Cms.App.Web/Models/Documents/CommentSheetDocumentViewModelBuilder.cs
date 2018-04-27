using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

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
        private CommentSheet m_commentSheet
        {
            get { return Document as CommentSheet; }
        }

        /// <summary>
        /// Gets the view model casted to a CommentSheetViewModel.
        /// </summary>
        private CommentSheetViewModel CommentSheetViewModel
        {
            get { return ViewModel as CommentSheetViewModel; }
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated view model for the document this builder is for.</returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new CommentSheetViewModel();
        }

        /// <summary>
        /// Gets the document number for the <see cref="CommentSheet"/>.
        /// </summary>
        /// <returns>The Document Number for the <see cref="CommentSheet"/></returns>
        public override string GetDocumentNumber()
        {
            return m_commentSheet.DocumentNumberBase;
        }

        /// <summary>
        /// Adds properties relevant to Comment Sheets.
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            var associatedChangeProposals = new List<ChangeProposal>();

            if (m_commentSheet.ChangeProposal != null)
            {
                associatedChangeProposals.Add(m_commentSheet.ChangeProposal);
            }

            if (m_commentSheet.ChangeProposalGroupBase != null)
            {
                associatedChangeProposals.AddRange(m_commentSheet.ChangeProposalGroupBase.ChangeProposals);
            }

            CommentSheetViewModel.AssociatedChangeProposals = associatedChangeProposals;
        }

        /// <summary>
        /// Retrieve the <see cref="DocumentOwner"/> for the <see cref="Domain.Models.Document"/> the view model is for.
        /// </summary>
        /// <returns>The <see cref="DocumentOwner"/>. for the <see cref="Domain.Models.Document"/> the view model is for.</returns>
        protected override DocumentOwner GetDocumentOwner()
        {
            return User.GetDocumentOwner(Document.Group);
        }
    }
}
