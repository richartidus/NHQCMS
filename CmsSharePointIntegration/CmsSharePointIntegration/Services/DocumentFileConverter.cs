using Microsoft.Office.Word.Server.Conversions;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharePointTemplates.Services
{
    class DocumentFileConverter
    {
        private const string WORD_AUTOMATION_SERVICES_NAME = "Word Automation Services";

        Stream OriginalFileStream;
        SyncConverter SyncConverter;

        public DocumentFileConverter(SPFile originalFile, SPUserToken userToken)
        {
            if (ValidateSharePointFile(originalFile))
            {
                throw new UnsupportedFileTypeException(string.Format(
                    "Files with extension '{0}' are not supported.",
                    GetExtension(originalFile.Name));
            }

            OriginalFileStream = originalFile.OpenBinaryStream();
            SyncConverter = GetSyncConverterWithUserToken(userToken);
        }

        public MemoryStream ConvertToPdf()
        {
            SyncConverter.Settings.OutputFormat = SaveFormat.PDF;

            var convertedStream = new MemoryStream();
            SyncConverter.Convert(OriginalFileStream, convertedStream);

            return convertedStream;
        }

        private SyncConverter GetSyncConverterWithUserToken(SPUserToken userToken)
        {
            var syncConverter = new SyncConverter(WORD_AUTOMATION_SERVICES_NAME);

            syncConverter.UserToken = userToken;

            return syncConverter;
        }

        public static bool ValidateSharePointFile(SPFile file)
        {
            var extension = GetExtension(file.Name);

            return !GetSupportedInputExtensions().Contains(extension);
        }

        private static string GetExtension(string path)
        {
            return Path.GetExtension(path);
        }

        private static IEnumerable<string> GetSupportedInputExtensions()
        {
            //Supported extensions based on list at:
            //https://msdn.microsoft.com/en-us/library/office/ee558830%28v=office.14%29.aspx

            var supportedExtensions = new List<string>
            {
                ".docx", ".docm", ".dotx", ".dotm", //Open XML File Format documents
                ".doc", ".dot",                     //Word 97-2003 documents
                ".rtf",                             //Rich Text Format files
                ".mht", ".mhtml",                   //Single File Web Pages
                ".xml"                              //Word 2003 XML Documents & Word XML Document
            };

            return supportedExtensions;
        }
    }
}
