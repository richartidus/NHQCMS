using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;

namespace Nato.Cms.Domain.Repositories.ModelMapping.BackgroundTasks
{
    /// <summary>
    /// Maps <see cref="DeleteUserBackgroundTask"/> to the database structure.
    /// </summary>
    internal class DeleteUserBackgroundTaskMap : EntityTypeConfiguration<DeleteUserBackgroundTask>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserBackgroundTaskMap"/> class.
        /// </summary>
        public DeleteUserBackgroundTaskMap()
        {
            ToTable(nameof(DeleteUserBackgroundTask));
            HasRequired<User>(u => u.Owner)
            .WithMany()
            .WillCascadeOnDelete(false);
        }
    }
}
