using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with instances of <see cref="OfficeSymbol"/>.
    /// </summary>
    public class OfficeSymbolService : BaseDbEntityService<OfficeSymbol>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public OfficeSymbolService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="OfficeSymbol"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="officeSymbol">The <see cref="OfficeSymbol"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(OfficeSymbol officeSymbol, Dictionary<string, string> modelErrors)
        {
            if (NameExists(officeSymbol))
            {
                modelErrors.Add(nameof(officeSymbol.Name), $"The {nameof(officeSymbol.Name)} '{officeSymbol.Name}' already exists.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="OfficeSymbol.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="officeSymbol"><see cref="OfficeSymbol"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="OfficeSymbol.Name"/> value, false otherwise.</returns>
        private bool NameExists(OfficeSymbol officeSymbol)
        {
            return UnitOfWork.GetRepository<OfficeSymbol>()
                .Get(repoOfficeSymbol => repoOfficeSymbol.Id != officeSymbol.Id, true)
                .Any(repoOfficeSymbol => string.Equals(repoOfficeSymbol.Name, officeSymbol.Name, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
