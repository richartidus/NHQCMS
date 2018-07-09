using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface service for interaction with <see cref="ImsDocument"/> entities.
    /// </summary>
    public interface IImsDocumentService : IBaseDbEntityService<ImsDocument>
    {
        /// <summary>
        /// Method for checking if any <see cref="ImsDocument"/>s have recently passed the end date of its silence procedure or end date.
        /// </summary>
        void SilenceProcedureOrForCommentsCheck();

        /// <summary>
        /// Method for checking if an <see cref="ImsDocument"/> has passed it's Silence Procedure or For Comments Procedure.
        /// </summary>
        /// <param name="documents">The <see cref="ImsDocument"/> to notify the action officers for.</param>
        void NotifyActionOfficers(IEnumerable<ImsDocument> documents);
    }
}
