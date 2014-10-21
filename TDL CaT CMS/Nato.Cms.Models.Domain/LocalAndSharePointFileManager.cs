using System.Collections.Generic;
using System.IO;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Models.Domain
{
    public class LocalAndSharePointFileManager
    {
        private const string LocalPath = @"C:\";

        public static bool NewDocument(DocumentFile docFile, DocumentType docType, Dictionary<string, string> metaTags,
            string groupName)
        {
            if (!DocumentFileGenerator.CreateNewDocument(docFile, docType, metaTags))
                return false;

            if (!SharePointFileHandler.CreateNewFile(metaTags["DocNumber"], docFile.Location, LocalPath))
                return false;

            return true;
        }

        public static bool CheckoutAndOpenDocument(string location,string fileName)
        {
            byte[] byteArray = SharePointFileHandler.GetExistingFile(fileName, location, LocalPath);

            if(byteArray==null)
                return false;
            string filePath = string.Format("{0}/{1}", LocalPath, fileName);
            File.WriteAllBytes(filePath,byteArray);

            if (!File.Exists(filePath))
                return false;

            System.Diagnostics.Process.Start(filePath);

            return true;
        }
    }
}
