using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="Branch"/> entities.
    /// </summary>
    public class BranchService : BaseDbEntityService<Branch>, IBranchService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public BranchService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="Branch"/> is in a valid state to be commited to a data store.
        /// </summary>
        /// <param name="branch">The <see cref="Branch"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(Branch branch, Dictionary<string, string> modelErrors)
        {
            base.Validate(branch, modelErrors);
            if (branch.BranchHead != null &&
                !branch.BranchHead.IsNatoSupportStaff())
            {
                throw new ModelInvalidException(nameof(branch.BranchHead), "Head of branch must be an Nhqc3s staff");
            }
        }
    }
}
