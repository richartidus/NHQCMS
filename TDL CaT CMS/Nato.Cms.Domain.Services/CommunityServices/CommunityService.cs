using Nato.Cms.Domain.Repositories;
using System;

namespace Nato.Cms.Domain.Services.CommunityServices
{
    /// <summary>
    /// Service for the interaction with a <see cref="CommunityService"/> entity.
    /// </summary>
    public class CommunityService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public CommunityService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit Of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }
    }
}
