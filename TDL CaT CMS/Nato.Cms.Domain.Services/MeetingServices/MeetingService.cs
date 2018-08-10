using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.MeetingServices.Interface;

namespace Nato.Cms.Domain.Services.MeetingServices
{
    /// <summary>
    /// Service for interacting with <see cref="Meeting"/> entities.
    /// </summary>
    public class MeetingService : BaseDbEntityService<Meeting>, IMeetingService
    {
        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interacting with the database.</param>
        public MeetingService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
        }
    }
}
