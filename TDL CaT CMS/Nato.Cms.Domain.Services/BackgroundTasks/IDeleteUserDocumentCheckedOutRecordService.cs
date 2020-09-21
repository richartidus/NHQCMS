using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <summary>
    /// Specifies the actions for managing <see cref="DeleteUserDocumentCheckedOutRecord"/> entities.
    /// </summary>
    public interface IDeleteUserDocumentCheckedOutRecordService : IBaseDbEntityService<DeleteUserDocumentCheckedOutRecord>
    {
        /// <summary>
        /// Deletes a <see cref="DeleteUserDocumentCheckedOutRecord"/> entity.
        /// </summary>
        /// <param name="id">The identifier of the <see cref="DeleteUserDocumentCheckedOutRecord"/> to de</param>
        void Delete(int id);
    }
}
