using System.Collections.Generic;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="DataLinkImplementationDetail"/> entities.
    /// </summary>
    public class DataLinkImplementationService : BaseDbEntityService<DataLinkImplementationDetail>, IDataLinkImplementationService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkImplementationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public DataLinkImplementationService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes a <see cref="DataLinkImplementationDetail"/> from the database.
        /// </summary>
        /// <param name="id">The Id of the <see cref="DataLinkImplementationDetail"/> to delete.</param>
        public void Delete(int id)
        {
            Repository.Delete(id);
        }

        /// <summary>
        /// Deletes a <see cref="DataLinkImplementationDetail"/> from the database.
        /// </summary>
        /// <param name="model">The <see cref="DataLinkImplementationDetail"/> to delete.</param>
        public void Delete(DataLinkImplementationDetail model)
        {
            Repository.Delete(model.Id);
        }

        protected override void Validate(DataLinkImplementationDetail entity, Dictionary<string, string> modelErrors)
        {
            if (entity.EndDate < entity.StartDate)
            {
                modelErrors.Add(nameof(entity.StartDate), "Start Date cannot be after the End Date.");
            }
        }
    }
}
