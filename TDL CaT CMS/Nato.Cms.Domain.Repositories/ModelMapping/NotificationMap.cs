using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between Notification entity type and database
    /// </summary>
    internal class NotificationMap : EntityTypeConfiguration<Notification>
    {
        public NotificationMap()
        {
            ToTable("Notification");
            HasKey(notification => notification.Id);

            Property(notification => notification.Time)
                .IsRequired();

            Property(notification => notification.Message)
                .IsRequired();
        }
    }
}
