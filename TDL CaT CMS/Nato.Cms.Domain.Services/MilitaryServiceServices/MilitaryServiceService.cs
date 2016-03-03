using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Services.MilitaryServiceServices
{
    /// <summary>
    /// Service for the interaction with a <see cref="MilitaryService"/> entity.
    /// </summary>
    public class MilitaryServiceService
    {
        /// <summary>
        /// Unit of work, used for database interaction.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, used for database interaction.</param>
        public MilitaryServiceService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Saves a military service object to the database.
        /// </summary>
        /// <param name="militaryService">Military service to save to the database.</param>
        public void SaveMilitaryService(MilitaryService militaryService)
        {
            ValidateMilitaryServiceModel(militaryService);
            var militaryServiceDomainModel = new MilitaryService(militaryService.Id)
            {
                Abbreviation = militaryService.Abbreviation,
                Name = militaryService.Name,
                Archived = militaryService.Archived
            };
            _unitOfWork.GetRepository<MilitaryService>().Save(militaryServiceDomainModel);
        }

        /// <summary>
        /// Set the <see cref="MilitaryService"/> to archived.
        /// </summary>
        /// <param name="militaryService">The <see cref="MilitaryService"/> to archive.</param>
        public void Archive(MilitaryService militaryService)
        {
            ModifyArchive(militaryService, true);
        }

        /// <summary>
        /// Unarchive a <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="militaryService">The <see cref="MilitaryService"/> to un-archive.</param>
        public void UnArchive(MilitaryService militaryService)
        {
            ModifyArchive(militaryService, false);
        }

        /// <summary>
        /// Modifies the archive parameter of <see cref="MilitaryService"/>.
        /// </summary>
        /// <param name="militaryService">The <see cref="MilitaryService"/> to modify.</param>
        /// <param name="status">What to set Archive to.</param>
        private void ModifyArchive(MilitaryService militaryService, bool status)
        {
            militaryService.Archived = status;
            _unitOfWork.GetRepository<MilitaryService>()
                .Save(militaryService);
        }

        /// <summary>
        /// Boolean value indicating whether an abbreviation value exists within the database.
        /// </summary>
        /// <param name="militaryServiceToExclude">The military service object to exclude from searching.</param>
        /// <returns>Boolean value indicating whether an abbreviation exists within the database.</returns>
        private bool AbbreviationExists(MilitaryService militaryServiceToExclude)
        {
            return _unitOfWork.GetRepository<MilitaryService>()
                .Get(militaryService => militaryService.Id != militaryServiceToExclude.Id, true)
                .Where(militaryService => militaryService.Abbreviation.ToLower() == militaryServiceToExclude.Abbreviation.ToLower())
                .Any();
        }

        /// <summary>
        /// Boolean value indicating whether a name for a military service exists within the database.
        /// </summary>
        /// <param name="militaryServiceToExclude">The military service object to exclude from searching.</param>
        /// <returns>Boolean value indicating whether a name exists within the database.</returns>
        private bool NameExists(MilitaryService militaryServiceToExclude)
        {
            return _unitOfWork.GetRepository<MilitaryService>()
                  .Get(militaryService => militaryService.Id != militaryServiceToExclude.Id, true)
                  .Where(militaryService => militaryService.Name.ToLower() == militaryServiceToExclude.Name.ToLower())
                  .Any();
        }

        /// <summary>
        /// Validate that the military service model does not contain values that already exist.
        /// If they do, add model errors to the model state.
        /// </summary>
        /// <param name="domainModel">Domain model to validate.</param>
        private void ValidateMilitaryServiceModel(MilitaryService domainModel)
        {
            var modelErrors = new Dictionary<string, string>();
            if (NameExists(domainModel))
            {
                modelErrors.Add(nameof(domainModel.Name), $"The Name {domainModel.Name} already exists.");
            }

            if (AbbreviationExists(domainModel))
            {
                modelErrors.Add(nameof(domainModel.Abbreviation), $"The Abbreviation {domainModel.Abbreviation} already exists.");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }
    }
}
