using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between LogEntry entity type and database.
    /// </summary>
    internal class LogEntryMap : EntityTypeConfiguration<LogEntry>
    {
        public LogEntryMap()
        {
            ToTable("LogEntry");
            HasKey(logEntry => logEntry.Id);

            Property(logEntry => logEntry.Time)
                .IsRequired();

            Property(logEntry => logEntry.Level)
                .IsRequired();

            Property(logEntry => logEntry.Logger)
                .IsRequired();

            Property(logEntry => logEntry.Message)
                .IsRequired();
        }
    }
}
