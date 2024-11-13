using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;

namespace Nato.Cms.Domain.Repositories.ModelMapping.BackgroundTasks
{
    /// <summary>
    /// Maps <see cref="UserBackgroundTask"/> to the database structure.
    /// </summary>
    internal class UserBackgroundTaskMap : EntityTypeConfiguration<UserBackgroundTask>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserBackgroundTaskMap"/> class.
        /// </summary>
        public UserBackgroundTaskMap()
        {
            ToTable(nameof(UserBackgroundTask));
            HasKey(userBackgroundTask => userBackgroundTask.Id);
            HasRequired<User>(u => u.UserAwaitingTask)
            .WithMany()
            .WillCascadeOnDelete(false);
        }
    }
}
