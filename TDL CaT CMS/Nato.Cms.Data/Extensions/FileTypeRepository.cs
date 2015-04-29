using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the FileType repository.
    /// </summary>
    public static class FileTypeRepository
    {
        /// <summary>
        /// Gets the FileType object for the extension 'docx'.
        /// </summary>
        /// <param name="repository">The FileType repository the extension method applies to.</param>
        /// <returns>FileType for the extension.</returns>
        public static FileType GetDocx(this GenericRepository<FileType> repository)
        {
            const string FILE_EXTENSION = "docx";
            return repository.Get(ft => ft.Extension == FILE_EXTENSION).First();
        }

        /// <summary>
        /// Gets the FileType object for the extension 'xlsx'.
        /// </summary>
        /// <param name="repository">The FileType repository the extension method applies to.</param>
        /// <returns>FileType for the extension.</returns>
        public static FileType GetXlsx(this GenericRepository<FileType> repository)
        {
            const string FILE_EXTENSION = "xlsx";
            return repository.Get(ft => ft.Extension == FILE_EXTENSION).First();
        }

        /// <summary>
        /// Gets the FileType object for the extension 'pdf'.
        /// </summary>
        /// <param name="repository">The FileType repository the extension method applies to.</param>
        /// <returns>FileType for the extension.</returns>
        public static FileType GetPdf(this GenericRepository<FileType> repository)
        {
            const string FILE_EXTENSION = "pdf";
            return repository.Get(ft => ft.Extension == FILE_EXTENSION).First();
        }
    }
}
