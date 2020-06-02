using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <summary>
    /// Specifies the actions for managing <see cref="DeleteUserDocumentCheckedOutRecord"/> entities.
    /// </summary>
    public interface IDeleteUserDocumentCheckedOutRecordService : IBaseDbEntityService<DeleteUserDocumentCheckedOutRecord>
    {
    }
}
