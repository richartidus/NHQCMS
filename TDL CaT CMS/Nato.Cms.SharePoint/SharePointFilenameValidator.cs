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
        /// <param name="filename">The file name to escape.</param>
        /// <returns>Escaped file name for use in SharePoint.</returns>
        public static string GetValidSharePointFilename(string filename)
        {
            var validFilename = filename;

            var illegalCharactersRegex = new Regex(@"([~""#%&*:<>?/{|}\\])");

            validFilename = illegalCharactersRegex.Replace(filename, "_");

            return validFilename;
        }
    }
}
