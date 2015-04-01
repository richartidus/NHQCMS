using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    public static class FileTypeRepository
    {
        public static FileType GetDocx(this GenericRepository<FileType> repository)
        {
            const string fileExtension = "docx";
            return repository.Get(ft => ft.Extension == fileExtension).First();
        }
    }
}
