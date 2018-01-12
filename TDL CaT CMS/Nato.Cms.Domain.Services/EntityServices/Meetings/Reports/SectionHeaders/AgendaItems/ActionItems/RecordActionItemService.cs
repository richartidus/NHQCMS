using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Service for working with <see cref="RecordActionItem"/>.
    /// </summary>
    public class RecordActionItemService : BaseActionItemService<RecordActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordActionItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Validates an <see cref="RecordActionItem"/> before saving to the data store.
        /// </summary>
        /// <param name="entity">Model being validated</param>
        /// <param name="modelErrors">Dictionary to add model errors to.</param>
        protected override void Validate(RecordActionItem entity, Dictionary<string, string> modelErrors)
        {
            // Ensure that at least one actionee is included, either via IncludeAllActionees, an explicit inclusion or a self exemption.
            if (entity.IncludeAllActionees == false
                && entity.ExplicitlyIncludedActionees.Any() == false
                && entity.SelfExemptedActionees.Any() == false)
            {
                modelErrors.Add(string.Empty, "At least one actionee must be included.");
            }
        }
    }
}
