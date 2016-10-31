using System;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Class for creating <see cref="File"/> models in tests.
    /// </summary>
    public static class FileModels
    {
        /// <summary>
        /// Return a valid file for use in tests.
        /// </summary>
        /// <param name="uploadedTime">Time that the file was uploaded.</param>
        /// <param name="user">User that uploaded the file.</param>
        /// <param name="id">The id of the file.</param>
        /// <returns>Valid file for use in tests.</returns>
        public static File GetValidFile(DateTime? uploadedTime = null, User user = null, int id = 1)
        {
            var userUploaded = user == null ? UserModels.GetValidUser() : user;

            return new File("Example File", new FileType("New File Type", "NFT", "Example Content"), user, uploadedTime, id);
        }
    }
}
