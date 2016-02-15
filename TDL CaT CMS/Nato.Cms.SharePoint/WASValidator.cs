using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Methods for validating files for use with Word Automation Services.
    /// Does not use WAS itself since it is only available when run on a SharePoint server.
    /// </summary>
    public static class WasValidator
    {
        /// <summary>
        /// Checks if the passed SharePoint file can be converted via Word Automation Services.
        /// </summary>
        /// <param name="file">The file to convert from.</param>
        /// <returns>True if file type is supported, false otherwise.</returns>
        public static bool CanConvertFile(File file)
        {
            if (file == null || file.Name == null)
            {
                return false;
            }

            var extension = GetExtension(file.Name);
            return GetSupportedInputExtensions().Contains(extension, StringComparer.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// Gets the extension from a file name / path.
        /// </summary>
        /// <param name="path">The file name or path to get the extension from.</param>
        /// <returns>Extension from path with the dot. Null if no extension.</returns>
        private static string GetExtension(string path)
        {
            return Path.GetExtension(path);
        }

        /// <summary>
        /// Gets an enumerable of file types that Word Automation Services can open.
        /// </summary>
        /// <returns>List of strings containing supported Word Automation Services extensions.</returns>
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
