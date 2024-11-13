using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <summary>
    /// Specifies the actions for managing <see cref="UserDocumentCheckedOutRecord"/> entities.
    /// </summary>
    public interface IUserDocumentCheckedOutRecordService : IBaseDbEntityService<UserDocumentCheckedOutRecord>
    {
        /// <summary>
        /// Deletes a <see cref="UserDocumentCheckedOutRecord"/> entity.
        /// </summary>
        /// <param name="id">The identifier of the <see cref="UserDocumentCheckedOutRecord"/> to de</param>
        void Delete(int id);

        /// <summary>
        /// Archives a <see cref="UserDocumentCheckedOutRecord"/> entity.
        /// </summary>
        /// <param name="id">The identifier of the <see cref="UserDocumentCheckedOutRecord"/> to de</param>
        void Archive(int id);
    }
}
