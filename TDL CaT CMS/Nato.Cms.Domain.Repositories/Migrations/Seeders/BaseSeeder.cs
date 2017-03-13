using System.Data.Entity;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Base class containing common logic shared between seeders.
    /// </summary>
    internal abstract class BaseSeeder : ISeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        protected BaseSeeder(DbContext dbContext)
        {
            DbContext = dbContext;
        }

        /// <summary>
        /// Gets the context to seed.
        /// </summary>
        protected DbContext DbContext { get; private set; }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public abstract void Seed();
    }
}
