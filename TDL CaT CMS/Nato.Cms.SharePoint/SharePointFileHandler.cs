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
        /// <param name="stream"></param>
        /// <returns></returns>
        public static bool CreateNewFile(string name, string location,MemoryStream stream)
        {
            try
            {
                ClientContext context = SharePointHelper.GetContext();
                string sharePointUrl = context.Url;
                Web website = context.Web;
                context.Load(website,w=>w.Webs,w=>w.Title);
                context.ExecuteQuery();
                using (var fs = new FileStream(name, FileMode.OpenOrCreate))
                {
                    Web web = website.Webs.ToList().First(w => w.Url.Replace(sharePointUrl, "").Equals(location));
                    List list = web.Lists.GetByTitle("Documents");
                    context.Load(list.RootFolder);
                    context.ExecuteQuery();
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
    }
}
