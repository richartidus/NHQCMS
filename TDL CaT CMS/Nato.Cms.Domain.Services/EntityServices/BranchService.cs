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
        /// Overriding the save method to validate that the Head of branch is an Nhqc3s support staff member.
        /// </summary>
        /// <param name="entityToSave">The entity to validate and save.</param>
        public override void Save(Branch entityToSave)
        {
            if (entityToSave.BranchHead != null &&
                !entityToSave.BranchHead.IsNatoSupportStaff())
            {
                throw new ModelInvalidException("BranchHead", "Head of branch must be an Nhqc3s staff");
            }

            base.Save(entityToSave);
        }
    }
}
