using System.IO;
using System.Text.RegularExpressions;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Class containing methods to validate a filename for use in SharePoint.
    /// </summary>
    public static class SharePointFilenameValidator
    {
        /// <summary>
        /// Escapes any illegal characters from the passed file name.
        /// </summary>
        /// <param name="fullFilename">The file name to escape.</param>
        /// <returns>Escaped file name for use in SharePoint.</returns>
        public static string GetValidSharePointFilename(string fullFilename)
        {
            var illegalCharactersRegex = new Regex(@"[~""#%&*:<>?/{|}\\]");
            fullFilename = illegalCharactersRegex.Replace(fullFilename, string.Empty);

            while (fullFilename.StartsWith("_") || fullFilename.StartsWith("."))
            {
                fullFilename = fullFilename.Remove(0, 1);
            }

            var fileName = Path.GetFileNameWithoutExtension(fullFilename);
            var fileExtension = Path.GetExtension(fullFilename);

            while (fileName.Contains(".."))
            {
                fileName = fileName.Replace("..", ".");
            }

            while (fileName.EndsWith("."))
            {
                fileName = fileName.Substring(0, fileName.Length - 1);
            }

            var invalidFilenameEndings = new[]
            {
                ".files", 
                "_files", 
                "-Dateien", 
                "_fichiers", 
                "_bestanden", 
                "_file", 
                "_archivos", 
                "-filer", 
                "_tiedostot", 
                "_pliki", 
                "_soubory", 
                "_elemei", 
                "_ficheiros", 
                "_arquivos", 
                "_dosyalar", 
                "_datoteke", 
                "_fitxers", 
                "_failid", 
                "_fails", 
                "_bylos", 
                "_fajlovi", 
                "_fitxategiak"
            };

            foreach (var invalidEnding in invalidFilenameEndings)
            {
                while (fileName.EndsWith(invalidEnding))
                {
                    fileName = fileName.Substring(0, fileName.Length - invalidEnding.Length);
                }
            }

            fullFilename = fileName + fileExtension;
            return fullFilename;
        }
    }
}
