using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="List"/>.
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Gets <see cref="File"/>s contained within the root folder of a <see cref="List"/>.
        /// </summary>
        /// <param name="list">List to get files from.</param>
        /// <returns>List of found files.</returns>
        public static IEnumerable<File> GetRootFiles(this List list)
        {
            var fileCollections = new List<FileCollection>();

            list.Context.Load(list.RootFolder.Files);
            list.Context.ExecuteQuery();
            fileCollections.Add(list.RootFolder.Files);

            return fileCollections.GetAsFiles();
        }
    }
}
