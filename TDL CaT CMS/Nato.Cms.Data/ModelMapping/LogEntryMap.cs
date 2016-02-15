using Nato.Cms.Common.Logging;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between LogEntry entity type and database.
    /// </summary>
    class LogEntryMap : EntityTypeConfiguration<LogEntry>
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
