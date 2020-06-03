using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <inheritdoc/>
    public class DeleteUserDocumentCheckedOutRecordService : BaseDbEntityService<DeleteUserDocumentCheckedOutRecord>, IDeleteUserDocumentCheckedOutRecordService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutRecordService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public DeleteUserDocumentCheckedOutRecordService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <inheritdoc/>
        public void Delete(int id)
        {
            UnitOfWork.GetRepository<DeleteUserDocumentCheckedOutRecord>().Delete(id);
        }
    }
}
