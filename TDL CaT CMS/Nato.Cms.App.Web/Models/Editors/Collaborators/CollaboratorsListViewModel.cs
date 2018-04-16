using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Client.Education;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Editors.Collaborators
{
    /// <summary>
    /// View model for editors which have a list of <see cref="Collaborators"/>.
    /// </summary>
    public class CollaboratorsListViewModel : IEnumerable<CollaboratorListViewModelItem>, IEnumerable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CollaboratorsListViewModel"/> class.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="Document"/> being used.</param>
        public CollaboratorsListViewModel(int documentId)
        {
            DocumentId = documentId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaboratorsListViewModel"/> class.
        /// </summary>
        /// <remarks>Empty constructor for MVC.</remarks>
        public CollaboratorsListViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the items to show in the list.
        /// </summary>
        public IEnumerable<CollaboratorListViewModelItem> CollaboratorViewModels { get; set; }
            = new List<CollaboratorListViewModelItem>();

        /// <summary>
        /// Gets or sets the Id of the <see cref="Document"/> that the <see cref="DocumentCollaboration"/> is for.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Return the <see cref="IEnumerator"/> for the view model.
        /// </summary>
        /// <returns>The <see cref="IEnumerator"/> for the view model.</returns>
        public IEnumerator<CollaboratorListViewModelItem> GetEnumerator()
        {
            return CollaboratorViewModels.GetEnumerator();
        }

        /// <summary>
        /// Return the <see cref="IEnumerator"/> for the view model.
        /// </summary>
        /// <returns>The <see cref="IEnumerator"/> for the view model.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
           return CollaboratorViewModels.GetEnumerator();
        }
    }
}