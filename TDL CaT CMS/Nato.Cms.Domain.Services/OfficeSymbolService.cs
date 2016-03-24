using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Service for working with instances of <see cref="OfficeSymbol"/>.
    /// </summary>
    public class OfficeSymbolService
    {
        /// <summary>
        /// Repository to use for data access of <see cref="OfficeSymbol"/>.
        /// </summary>
        private readonly GenericRepository<OfficeSymbol> _officeSymbolRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolService"/> class.
        /// </summary>
        /// <param name="officeSymbolRepository">Repository to use for data access of <see cref="OfficeSymbol"/>.</param>
        public OfficeSymbolService(GenericRepository<OfficeSymbol> officeSymbolRepository)
        {
            _officeSymbolRepository = officeSymbolRepository;
        }

        /// <summary>
        /// Gets an active (unarchived) <see cref="OfficeSymbol"/> from the repository.
        /// </summary>
        /// <param name="id">Data store ID of the symbol to retrieve.</param>
        /// <returns>Retrieved symbol.</returns>
        public OfficeSymbol GetActiveSymbol(int id)
        {
            var activeSymbol = _officeSymbolRepository
                .Get(officeSymbol =>
                    officeSymbol.Id == id
                    && !officeSymbol.Archived)
                .SingleOrDefault();

            if (activeSymbol == null)
            {
                throw new EntityNotFoundException(
                    $"Unable to find an unarchived {nameof(OfficeSymbol)} with the ID {id}.");
            }

            return activeSymbol;
        }

        /// <summary>
        /// Get all <see cref="OfficeSymbol"/> entities that have their <see cref="DataStoreEntityBase.Archived"/>
        /// property set to true.
        /// </summary>
        /// <returns>All archived symbols.</returns>
        public IEnumerable<OfficeSymbol> GetInactiveSymbols()
        {
            return _officeSymbolRepository.Get(officeSymbol => officeSymbol.Archived, true);
        }

        /// <summary>
        /// Saves changes to a new or modified <see cref="OfficeSymbol"/> to the repository.
        /// </summary>
        /// <param name="officeSymbol">The new or modified symbol.</param>
        public void Save(OfficeSymbol officeSymbol)
        {
            ValidateModel(officeSymbol);
            _officeSymbolRepository.Save(officeSymbol);
        }

        /// <summary>
        /// Archives an <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="officeSymbol">The office symbol to archive.</param>
        /// <param name="archive">True to archive, false to unarchive.</param>
        public void Archive(OfficeSymbol officeSymbol, bool archive = true)
        {
            _officeSymbolRepository.Archive(officeSymbol, archive);
        }

        /// <summary>
        /// Ensures that a <see cref="OfficeSymbol"/> is in a valid state to be committed
        /// to a data store.
        /// </summary>
        /// <param name="officeSymbol">The symbol to validate.</param>
        private void ValidateModel(OfficeSymbol officeSymbol)
        {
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
            return _officeSymbolRepository
                .Get(
                    existingSymbol => existingSymbol.Id != modifiedSymbol.Id && existingSymbol.Name == modifiedSymbol.Name,
                    true)
                .Any();
        }
    }
}
