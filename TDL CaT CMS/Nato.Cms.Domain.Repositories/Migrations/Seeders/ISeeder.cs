using System.Data.Entity;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Interface for classes that seed a <see cref="DbContext"/>.
    /// </summary>
    internal interface ISeeder
    {
        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        void Seed();
    }
}
