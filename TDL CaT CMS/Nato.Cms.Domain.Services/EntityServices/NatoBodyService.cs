using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for <see cref="NatoBody"/> entities.
    /// </summary>
    public class NatoBodyService : DocumentOwnerService<NatoBody>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoBodyService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
