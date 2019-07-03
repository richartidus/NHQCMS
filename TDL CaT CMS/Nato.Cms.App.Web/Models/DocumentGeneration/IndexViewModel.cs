using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.DocumentGeneration
{
    /// <summary>
    /// View model containing the properties required for document generation.
    /// </summary>
    public class IndexViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IndexViewModel"/> class.
        /// </summary>
        /// <param name="groups">The <see cref="IEnumerable{Group}"/>s the user belongs to.</param>
        /// <param name="documents">The list of NATO <see cref="IEnumerable{DocumentType}"/>s.</param>
        /// <param name="isUserNatoStaff">Indicates if the logged in user is a NATO staff member.</param>
        public IndexViewModel(IEnumerable<Group> groups, IEnumerable<DocumentType> documents, bool isUserNatoStaff)
        {
            UserGroups = groups.Select(group => new GroupListItemViewModel{ Id = group.Id, Name = group.Name });
            DefaultGroupId = UserGroups.First().Id;
            NhqDocumentTypes = documents.Select(document => new DocumentListItemViewModel { Id = document.Id, Name = document.Name });
            IsUserNatoStaff = isUserNatoStaff;
        }

        /// <summary>
        /// Gets or sets a value indicating if the logged in user is a NATO staff member.
        /// </summary>
        public bool IsUserNatoStaff { get; set; }

        /// <summary>
        /// Gets or sets a default see cref="Group"/>id (hack, used when a NATO document is selected).
        /// </summary>
        public int DefaultGroupId { get; set; }

        /// <summary>
        /// Gets or sets a list of the logged in users <see cref="Group"/>s.
        /// </summary>
        public IEnumerable<GroupListItemViewModel> UserGroups { get; set; }

        /// <summary>
        /// Gets or sets a list of NATO <see cref="DocumentType"/>s.
        /// </summary>
        public IEnumerable<DocumentListItemViewModel> NhqDocumentTypes { get; set; }
    }
}