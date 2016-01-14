using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoService
{
    public class FileSystem : IFileSystem
    {
        public void Delete(string location)
        {
            File.Delete(location);
        }
    }
}
