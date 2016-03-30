using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Builds view model for showing the details of an <see cref="McmDocument"/>.
    /// </summary>
    public class McmDocumentViewModelBuilder : ImsDocumentViewModelBuilderBase
    {
        /// <summary>
        /// Gets the name of the view to use for this document type.
        /// </summary>
        public override string ViewName => "McmDocument";

        /// <summary>
        /// Gets the view model that is being constructed.
        /// </summary>
        private McmDocumentViewModel McmDocumentViewModel => m_ViewModel as McmDocumentViewModel;

        /// <summary>
        /// Gets the document the view models is being constructed for.
        /// </summary>
        private McmDocument McmDocument => m_Document as McmDocument;

        /// <summary>
        /// Returns the model to use in <see cref="DocumentViewModelBuilderBase.m_ViewModel"/>.
        /// </summary>
        /// <returns>MCM document view model for the base builder class.</returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new McmDocumentViewModel();
        }

        /// <summary>
        /// Sets properties specific to the <see cref="McmDocumentViewModel"/>.
        /// </summary>
        protected override void AddAdditionalConcretePropertiesToViewModel()
        {
            McmDocumentViewModel.TteNumber = McmDocument.TteNumber;
        }
    }
}