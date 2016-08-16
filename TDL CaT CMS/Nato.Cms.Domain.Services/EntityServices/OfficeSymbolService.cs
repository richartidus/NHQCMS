using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;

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
        /// Gets the repository to use for data access of <see cref="OfficeSymbol"/>.
        /// </summary>
        private GenericRepository<OfficeSymbol> OfficeSymbolRepository => UnitOfWork.GetRepository<OfficeSymbol>();

        /// <summary>
        /// Ensures that a <see cref="OfficeSymbol"/> is in a valid state to be committed
        /// to a data store.
        /// </summary>
        /// <param name="officeSymbol">The symbol to validate.</param>
        protected override void Validate(OfficeSymbol officeSymbol)
        {
            base.Validate(officeSymbol);

            var modelErrors = new Dictionary<string, string>();

            if (DuplicateExists(officeSymbol))
            {
                modelErrors.Add(nameof(officeSymbol.Name), $"The {nameof(officeSymbol.Name)} '{officeSymbol.Name}' already exists.");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Checks if the <see cref="OfficeSymbol.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="modifiedSymbol">The symbol with the name to check for.</param>
        /// <returns>True if there is already a usage of the name, false otherwise.</returns>
        private bool DuplicateExists(OfficeSymbol modifiedSymbol)
        {
            return OfficeSymbolRepository
                .Get(
                    existingSymbol => existingSymbol.Id != modifiedSymbol.Id && existingSymbol.Name == modifiedSymbol.Name,
                    true)
                .Any();
        }
    }
}
