 using System.IO;
 using System.Linq;
 using Microsoft.SharePoint.Client;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.SharePoint
{
    public class SharePointFileHandler
    {
        /// <summary>
        /// create a new file and upload to sharepoint as a stream
        /// </summary>
        /// <param name="name"></param>
        /// <param name="location"></param>
        /// <param name="localLocation"></param>
        /// <returns></returns>
        public static bool CreateNewFile(string name, string location,string localLocation)
        {
            try
            {
                ClientContext context;
                Web web;
                List list = GetGroupList(location, out context, out web);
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
        /// gets existing file from sharepoint and checks it out
        /// </summary>
        /// <param name="name"></param>
        /// <param name="location"></param>
        /// <param name="localPath"></param>
        /// <returns></returns>
        public static byte[] GetExistingFile(string name,string location,string localPath)
        {
            ClientContext context;
            Web web;
            byte[] array;

            var list = GetGroupList(location, out context, out web);
            File file = web.GetFileByServerRelativeUrl(string.Format("{0}/{1}", list.RootFolder.ServerRelativeUrl, name));
            context.Load(file);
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
        /// collects all the data required to create or edit a sharepoint file
        /// </summary>
        /// <param name="location"></param>
        /// <param name="context"></param>
        /// <param name="web"></param>
        /// <returns></returns>
        private static List GetGroupList(string location, out ClientContext context, out Web web)
        {
            context = SharePointHelper.GetContext();
            string sharePointUrl = context.Url;
            Web website = context.Web;
            context.Load(website, w => w.Webs, w => w.Lists);
            context.ExecuteQuery();
            web = website.Webs.ToList().First(w => w.Url.Replace(sharePointUrl, "").Equals(location));
            List list = web.Lists.GetByTitle("Documents");
            context.Load(list.RootFolder);
            context.ExecuteQuery();
            return list;
        }
    }
}
