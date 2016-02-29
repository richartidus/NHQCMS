using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Interfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.MilitaryServices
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
        /// Boolean value indicating whether an abbreviation value exists within the database.
        /// </summary>
        /// <param name="militaryServiceToExclude">The military service object to exclude from searching.</param>
        /// <returns>Boolean value indicating whether an abbreviation exists within the database.</returns>
        public bool AbbreviationExists(IMilitaryService militaryServiceToExclude)
        {
            return _unitOfWork.GetRepository<MilitaryService>()
          .Get(militaryService => militaryService.Abbreviation.ToLower() == militaryServiceToExclude.Abbreviation.ToLower()
          && militaryService.Id != militaryServiceToExclude.Id)
          .Any();
        }

        /// <summary>
        /// Boolean value indicating whether a name for a military service exists within the database.
        /// </summary>
        /// <param name="militaryServiceToExclude">The military service object to exclude from searching.</param>
        /// <returns>Boolean value indicating whether a name exists within the database.</returns>
        public bool NameExists(IMilitaryService militaryServiceToExclude)
        {
           return _unitOfWork.GetRepository<MilitaryService>()
                 .Get(militaryService => militaryService.Name.ToLower() == militaryServiceToExclude.Name.ToLower()
                 && militaryService.Id != militaryServiceToExclude.Id)
                 .Any();
        }

        /// <summary>
        /// Saves a military service object to the database.
        /// </summary>
        /// <param name="militaryService">Military service to save to the database.</param>
        public void SaveMilitaryService(IMilitaryService militaryService)
        {
            var militaryServiceDomainModel = new MilitaryService(militaryService.Id)
            {
                Abbreviation = militaryService.Abbreviation,
                Name = militaryService.Name,
                Archived = militaryService.Archived
            };
            _unitOfWork.GetRepository<MilitaryService>().Save(militaryServiceDomainModel);
        }
    }
}
