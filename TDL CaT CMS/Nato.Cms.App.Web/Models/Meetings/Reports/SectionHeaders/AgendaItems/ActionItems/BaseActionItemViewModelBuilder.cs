using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Builder containing logic shared by all view model builders for <see cref="BaseActionItem"/> entities.
    /// </summary>
    public abstract class BaseActionItemViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        protected BaseActionItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Gets the Unit of work to use for data access.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> that the <see cref="BaseActionItem"/> will be associated with.
        /// </summary>
        protected abstract Meeting Meeting { get; }

        /// <summary>
        /// Gets the <see cref="DocumentOwner"/>s that can be actionees for the new action item.
        /// </summary>
        /// <returns>List of actionees.</returns>
        /// <remarks>
        /// Available actionees consist of:
        /// 1) All <see cref="NatoBody"/> entities.
        /// 2) The <see cref="SupportStaff"/> entity assigned to the <see cref="Group"/> the action item is being
        ///    raised against.
        /// 3) All <see cref="Nation"/> entities in the <see cref="Releasability"/> of the <see cref="Domain.Models.Meeting"/>.
        /// </remarks>
        protected IEnumerable<DocumentOwner> GetAvailableActionees()
        {
            var availableActionees = new List<DocumentOwner>();

            availableActionees.AddRange(UnitOfWork.GetRepository<NatoBody>().Get());
            availableActionees.Add(Meeting.Group.SupportStaff);
            availableActionees.AddRange(Meeting.Releasability.AllNations.Where(nation => nation.Archived == false));
            availableActionees.AddRange(UnitOfWork.GetRepository<MultinationalOrganisation>().UnderlyingDbSet());
            availableActionees.AddRange(UnitOfWork.GetRepository<AdditionalAccountRole>().UnderlyingDbSet());

            return availableActionees;
        }
    }
}