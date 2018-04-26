using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Editors.Collaborators;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for the <see cref="CollaboratorsListViewModel"/>.
    /// </summary>
    [TestClass]
    public class CollaboratorsListViewModelTests
    {
        /// <summary>
        /// Ensures that providing the DocumentId sets the <see cref="CollaboratorsListViewModel.DocumentId"/> property.
        /// </summary>
        [TestMethod]
        public void CollaboratorsListViewModel_GivenDocumentId_SetsDocumentId()
        {
            const int documentId = 5;

            var viewModel = new CollaboratorsListViewModel(documentId);

            Assert.AreEqual(documentId, viewModel.DocumentId);
        }

        /// <summary>
        /// Ensures that requesting the enumerator for the <see cref="CollaboratorsListViewModel"/> returns the 
        /// enumerator for the <see cref="CollaboratorsListViewModel.CollaboratorViewModels"/>.
        /// </summary>
        [TestMethod]
        public void GetEnumerator_GivenViewModels_ReturnsEnumerator()
        {
            var viewModel = new CollaboratorsListViewModel(1);

            IEnumerator<CollaboratorListViewModelItem> enumerator = viewModel.GetEnumerator();

            Assert.AreEqual(viewModel.CollaboratorViewModels.GetEnumerator(), enumerator);
        }
    }
}
