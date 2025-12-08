using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.BackgroundTasks;

namespace Nato.Cms.Domain.Repositories.ModelMapping.BackgroundTasks
{
    /// <summary>
    /// Maps <see cref="UserDocumentCheckedOutRecord"/> to the database structure.
    /// </summary>
    internal class UserDocumentCheckedOutRecordMap : EntityTypeConfiguration<UserDocumentCheckedOutRecord>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserDocumentCheckedOutRecordMap"/> class.
        /// </summary>
        public UserDocumentCheckedOutRecordMap()
        {
            ToTable(nameof(UserDocumentCheckedOutRecord));
            HasKey(userDocumentCheckedOutRecord => userDocumentCheckedOutRecord.Id);
        }
    }
}
