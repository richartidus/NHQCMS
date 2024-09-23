using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Domain.Models;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Services.ListBuilderService
{
    /// <summary>
    /// Interface for the <see cref="Implementations.ListBuilderService"/>.
    /// </summary>
    public interface IListBuilderService
    {
        /// <summary>
        /// Gets a list of <see cref="Nation"/>s.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{T}"/> of <see cref="DataSelectListItem"/></returns>
        IEnumerable<DataSelectListItem> GetNationalities();

        /// <summary>
        /// Gets a list of NATO <see cref="Nation"/>s.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{T}"/> of <see cref="DataSelectListItem"/></returns>
        IEnumerable<DataSelectListItem> GetDelegations();

        /// <summary>
        /// Gets a list of candidate Heads of Delegation.
        /// </summary>
        /// <param name="groupAccount">The <see cref="Account"/> for whom the list is required.</param>
        /// <returns>A <see cref="SelectList"/></returns>
        SelectList GetCandidateHods(Account groupAccount);
    }
}
