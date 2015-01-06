using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the LogEntry model.
    /// </summary>
    public class LogEntryRepository : EntityFrameworkRepositoryBase<LogEntry, int>, ILogEntryRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Name of the connection string in the config file.</param>
        public LogEntryRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
