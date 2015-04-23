using System.IO;
using System.Linq;
using System.Net;
using Microsoft.SharePoint.Client;
using File = Microsoft.SharePoint.Client.File;
using Nato.Cms.Common.Logging;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Handles working with files on the SharePoint server.
    /// </summary>
    public class SharePointFileHandler
    {
        /// <summary>
        /// Context to use when working with SharePoint.
        /// </summary>
        private readonly ClientContext m_context;

        /// <summary>
        /// Creates a new instance of the SharePoint file handler.
        /// </summary>
        /// <param name="context">The context to execute operations as.</param>
        public SharePointFileHandler(ClientContext context)
        {
            m_context = context;
        }

        /// <summary>
        /// Returns the Web at the base of the SharePoint site in the client context.
        /// </summary>
        /// <returns>Web of the main top-level web of the client context.</returns>
        public Web GetBaseWeb()
        {
            var baseWeb = LoadClientObject(m_context.Web);
            return baseWeb;
        }

        /// <summary>
        /// Loads a ClientObject from SharePoint and immediately executes the query.
        /// </summary>
        /// <typeparam name="T">Type of the ClientObject to load.</typeparam>
        /// <param name="clientObject">The client object to load.</param>
        /// <returns>The loaded client object.</returns>
        private T LoadClientObject<T>(T clientObject)
            where T : ClientObject
        {
            m_context.Load(clientObject);
            m_context.ExecuteQuery();

            return clientObject;
        }

        /// <summary>
        /// Creates a file in a SharePoint list.
        /// </summary>
        /// <param name="list">The list to store the file in.</param>
        /// <param name="fileName">The file name to use in the URL.</param>
        /// <param name="stream">The contents of the file being created.</param>
        /// <returns>The SharePoint file created.</returns>
        public File StoreFileInList(List list, string fileName, Stream stream)
        {
            var fileCreationInformation = new FileCreationInformation
            {
                ContentStream = stream,
                Overwrite = false,
                Url = SharePointHelper.GetUrlOfString(fileName)
            };

            var createdFile = list.RootFolder.Files.Add(fileCreationInformation);
            m_context.ExecuteQuery();
            return createdFile;
        }

        /// <summary>
        /// Reads a file from SharePoint to a MemoryStream.
        /// </summary>
        /// <param name="fileRelativeUrl">Path to the required file relative to the SP site.</param>
        /// <returns>MemoryStream containing file contents.</returns>
        public MemoryStream ReadFileToMemoryStream(string fileRelativeUrl)
        {
            var fileInformation = File.OpenBinaryDirect(m_context, fileRelativeUrl);

            var memoryStream = new MemoryStream();
            fileInformation.Stream.CopyTo(memoryStream);

            return memoryStream;
        }

        /// <summary>
        /// create a new file and upload to sharepoint as a stream
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupName"></param>
        /// <param name="localLocation"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static bool CreateNewFile(string name, string groupName,string localLocation,Cookie cookie, ILogger logger)
        {
            try
            {
                ClientContext context;
                Web web;
                List list = GetGroupList(groupName,cookie, out context, out web, logger);
                context.Load(list.RootFolder);
                context.ExecuteQuery();

                using (var fs = new FileStream(string.Format("{0}/{1}",localLocation,name), FileMode.OpenOrCreate))
                {
                    string fileurl = string.Format("{0}/{1}", list.RootFolder.ServerRelativeUrl, name);
                    File.SaveBinaryDirect(context, fileurl, fs, true);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// gets existing file from sharepoint and checks it out if checkout==true
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupName"></param>
        /// <param name="localPath"></param>
        /// <param name="checkout"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static byte[] GetExistingFile(string name,string groupName,string localPath,bool checkout,Cookie cookie, ILogger logger)
        {
            ClientContext context;
            Web web;
            byte[] array;
            if (name.Contains("template"))
            {
                groupName = "Templates";
            }
            List list = GetGroupList(groupName, cookie, out context, out web, logger);
            File file = web.GetFileByServerRelativeUrl(string.Format("{0}/{1}", list.RootFolder.ServerRelativeUrl, name));
            context.Load(file, f=>f.CheckOutType,f=>f.ServerRelativeUrl);
            context.ExecuteQuery();
            if(checkout && file.CheckOutType==CheckOutType.None)
                file.CheckOut();

            context.ExecuteQuery();
            FileInformation fileInfo = File.OpenBinaryDirect(context, file.ServerRelativeUrl);

            using (MemoryStream tempStream = new MemoryStream())
            {
                byte[] buffer = new byte[8 * 1024];
                int byteReadInLastRead;
                while ((byteReadInLastRead = fileInfo.Stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    tempStream.Write(buffer, 0, byteReadInLastRead);
                }
                array = tempStream.ToArray();
            }
            return array;
        }

        /// <summary>
        /// discard any changes made while checked out
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="groupName"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static bool DiscardCheckout(string fileName, string groupName,Cookie cookie, ILogger logger)
        {
            ClientContext context;
            Web web;
            List list = GetGroupList(groupName, cookie, out context, out web, logger);
            File file = web.GetFileByServerRelativeUrl(string.Format("{0}/{1}", list.RootFolder.ServerRelativeUrl, fileName));
            context.Load(file,f=>f.CheckOutType);
            context.ExecuteQuery();
            if (file.CheckOutType != CheckOutType.None)
                file.UndoCheckOut();

            context.ExecuteQuery();

            return true;
        }

        /// <summary>
        /// check the file in with a change description for sharepoint
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="groupName"></param>
        /// <param name="description"></param>
        /// <param name="localPath"></param>
        /// <param name="email"></param>
        /// <param name="cookie"></param>
        /// <param name="logger" />
        /// <returns></returns>
        public static bool CheckInWithChangeDescription(string fileName, string groupName, string description,
            string localPath, string email,Cookie cookie, ILogger logger)
        {
            ClientContext context;
            Web web;
            List list = GetGroupList(groupName,cookie, out context, out web, logger);
            File file = web.GetFileByServerRelativeUrl(string.Format("{0}/{1}", list.RootFolder.ServerRelativeUrl, fileName));
            context.Load(file, f => f.CheckedOutByUser,f=>f.CheckOutType,f=>f.CheckedOutByUser.Email);
            context.ExecuteQuery();
            if (file.CheckOutType == CheckOutType.None)
                return false;

            if (!file.CheckedOutByUser.Email.ToLower().Equals(email.ToLower()))
                return false;

            UpdateExistingFile(fileName, groupName, localPath,cookie, logger);
            file.CheckIn(description, CheckinType.MinorCheckIn);
            context.ExecuteQuery();

            context.Load(file, f=>f.CheckOutType);
            context.ExecuteQuery();

            return (file.CheckOutType==CheckOutType.None);
        }

        /// <summary>
        /// check the availability of a document for checking out or editing by a user.
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="groupName"></param>
        /// <param name="email"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static bool CheckDocumentAvailability(string fileName, string groupName, string email,Cookie cookie, ILogger logger)
        {
            ClientContext context;
            Web web;
            List list = GetGroupList(groupName,cookie, out context, out web, logger);
            File file = web.GetFileByServerRelativeUrl(string.Format("{0}/{1}", list.RootFolder.ServerRelativeUrl, fileName));
            context.Load(file, f => f.CheckedOutByUser, f => f.CheckOutType, f => f.CheckedOutByUser.Email);
            context.ExecuteQuery();

            if (file.CheckOutType != CheckOutType.None && file.CheckedOutByUser.Email.ToLower().Equals(email.ToLower()))
                return true;

            return (file.CheckOutType == CheckOutType.None);
        }

        /// <summary>
        /// update the document stored in sharepoint
        /// </summary>
        /// <param name="name"></param>
        /// <param name="groupName"></param>
        /// <param name="localPath"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static bool UpdateExistingFile(string name, string groupName, string localPath,Cookie cookie, ILogger logger)
        {
            try
            {
                ClientContext context;
                Web web;
                byte[] array;
                List list = GetGroupList(groupName,cookie, out context, out web, logger);
                File file =
                    web.GetFileByServerRelativeUrl(string.Format("{0}/{1}", list.RootFolder.ServerRelativeUrl, name));
                context.Load(file);
                context.ExecuteQuery();
                
                using (var fs = new FileStream(string.Format("{0}/{1}", localPath, name), FileMode.OpenOrCreate))
                {
                    using (MemoryStream tempStream = new MemoryStream())
                    {
                        byte[] buffer = new byte[8*1024];
                        int byteReadInLastRead;
                        while ((byteReadInLastRead = fs.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            tempStream.Write(buffer, 0, byteReadInLastRead);
                        }
                        array = tempStream.ToArray();
                    }
                }
                file.SaveBinary(new FileSaveBinaryInformation{Content = array});
                context.ExecuteQuery();
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// collects all the data required to create or edit a sharepoint file
        /// </summary>
        /// <param name="location"></param>
        /// <param name="cookie"></param>
        /// <param name="context"></param>
        /// <param name="web"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        private static List GetGroupList(string location,Cookie cookie, out ClientContext context, out Web web, ILogger logger)
        {
            SharePointContextFactory sharePoint = new SharePointContextFactory(cookie, logger);
            context = sharePoint.GetSharePointContext();
            Web website = context.Web;
            context.Load(website, w => w.Webs, w => w.Lists,w=>w.CustomMasterUrl);
            context.ExecuteQuery();
            web = website.Webs.ToList().First(w => w.Url.Equals(SharePointHelper.GetSiteUrl(location)));
            List list = web.Lists.GetByTitle("Documents");
            context.Load(list.RootFolder);
            context.ExecuteQuery();
            return list;
        }
    }
}
