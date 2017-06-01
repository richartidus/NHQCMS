using System.Data.Entity;
using System.Data.Entity.Migrations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeds additional compressed archive file types into the database.
    /// </summary>
    internal class AddArchiveFileTypeSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddArchiveFileTypeSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public AddArchiveFileTypeSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            DbContext.Set<FileType>().AddOrUpdate(
                fileType => new { fileType.Extension, fileType.ContentType },
                new FileType("Compressed Archive", "zip", "application/x-zip-compressed"));
        }
    }
}
