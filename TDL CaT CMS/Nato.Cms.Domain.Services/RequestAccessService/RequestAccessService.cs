using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.RequestAccessService
{
    /// <summary>
    /// Service for working with the requesting of access the system.
    /// </summary>
    public class RequestAccessService
    {
        /// <summary>
        /// Unit of work to retrieve entities from.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestAccessService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to retrieve entities from.</param>
        public RequestAccessService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Return a value indicating whether a <see cref="Group"/> has active users.
        /// </summary>
        /// <param name="group">Group to determine whether has active users.</param>
        /// <returns>Boolean value indicating whether a <see cref="Group"> has active users.</see>/></returns>
        public bool GroupHasUsers(Group group)
        {
            throw new NotImplementedException();
        }
    }
}