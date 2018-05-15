using System;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="Platform"/> entities.
    /// </summary>
    public class PlatformService : BaseDbEntityService<Platform>, IPlatformService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public PlatformService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes a <see cref="Platform"/> from the database.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Platform"/> to delete.</param>
        public void Delete(int id)
        {
            try
            {
                Repository.Delete(id);
            }
            catch (ArgumentNullException)
            {
                throw new ArgumentNullException(nameof(id), "The Id cannot be null");
            }
        }

        /// <summary>
        /// Deletes a <see cref="Platform"/> from the database.
        /// </summary>
        /// <param name="model">The <see cref="Platform"/> to delete.</param>
        public void Delete(Platform model)
        {
            try
            {
                Repository.Delete(model.Id);
            }
            catch (ArgumentNullException)
            {
                throw new ArgumentNullException(nameof(model.Id), "The model cannot be null");
            }
        }
    }
}
