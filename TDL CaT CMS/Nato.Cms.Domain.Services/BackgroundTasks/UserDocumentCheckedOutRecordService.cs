using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <inheritdoc/>
    public class UserDocumentCheckedOutRecordService : BaseDbEntityService<UserDocumentCheckedOutRecord>, IUserDocumentCheckedOutRecordService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserDocumentCheckedOutRecordService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public UserDocumentCheckedOutRecordService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <inheritdoc/>
        public void Delete(int id)
        {
            UnitOfWork.GetRepository<UserDocumentCheckedOutRecord>().Delete(id);
        }

        /// <inheritdoc/>
        public void Archive(int id)
        {
            var userDocumentCheckedOutRecord = UnitOfWork.GetRepository<UserDocumentCheckedOutRecord>().Get(id);
            userDocumentCheckedOutRecord.Archived = true;
            Save(userDocumentCheckedOutRecord);
        }
    }
}
