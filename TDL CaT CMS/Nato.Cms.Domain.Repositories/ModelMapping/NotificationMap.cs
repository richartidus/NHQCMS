using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between Notification entity type and database
    /// </summary>
    internal class NotificationMap : EntityTypeConfiguration<Notification>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationMap"/> class.
        /// </summary>
        public NotificationMap()
        {
            ToTable(nameof(Notification));

            HasKey(notification => notification.Id);

            HasRequired(notification => notification.User);

            Property(notification => notification.Time)
                .IsRequired();

            Property(notification => notification.Message)
                .IsRequired();
        }
    }
}
