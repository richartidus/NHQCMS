using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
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

        /// <summary>
        /// Overriding save method to ensure that when the <see cref="Classification"/> is set to 'Public', It sets the <see cref="Releasability"/> to 'None'.
        /// </summary>
        /// <param name="entityToSave">The Entity to save to the database.</param>
        public override void Save(Meeting entityToSave)
        {
            if (entityToSave.Classification.Name == Classification.PublicName)
            {
                entityToSave.Releasability = _unitOfWork.GetRepository<Releasability>()
                    .UnderlyingDbSet()
                    .Where(x => x.Name == Releasability.NoneName)
                    .SingleOrDefault();
            }

            if (entityToSave.Classification.Name != Classification.PublicName
                && entityToSave.Releasability == null)
            {
                throw new ModelInvalidException("Releasability", "Cannot be null.");
            }

            base.Save(entityToSave);
        }
    }
}
