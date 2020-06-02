using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.BackgroundTasks;

namespace Nato.Cms.Domain.Repositories.ModelMapping.BackgroundTasks
{
    /// <summary>
    /// Maps <see cref="DeleteUserDocumentCheckedOutRecord"/> to the database structure.
    /// </summary>
    internal class DeleteUserDocumentCheckedOutRecordMap : EntityTypeConfiguration<DeleteUserDocumentCheckedOutRecord>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutRecordMap"/> class.
        /// </summary>
        public DeleteUserDocumentCheckedOutRecordMap()
        {
            ToTable(nameof(DeleteUserDocumentCheckedOutRecord));
        }
    }
}
