using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Nato.Cms.SharePoint;
using Nato.Cms.Common.Logging;

namespace Nato.Cms.Models.Domain
{
    public class LocalAndSharePointFileManager
    {
        public const string LocalPath = "/docs";
        public const string Success = "true";
        private const string TemplatesPath = "{0}_template";

        /// <summary>
        /// create new document with the DocumentFileGenerator, then upload to sharepoint with the SharePointFileHandler
        /// </summary>
        /// <param name="docFile"></param>
        /// <param name="metaTags"></param>
        /// <param name="groupName"></param>
        /// <param name="docType"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns>SUCCESS if both stages of the creation process were successfull, otherwise returns error message</returns>
        public static string NewDocument(Revision docFile, Dictionary<string, string> metaTags, string groupName,Cookie cookie, ILogger logger)
        {
            //string location = AppDomain.CurrentDomain.BaseDirectory + LocalPath;

            //string localTemplateName = String.Format(TemplatesPath+docType.FileType.TemplateExtension, docType.Name);
            //string file;
            //string result = CheckoutDocument(groupName, localTemplateName, false,cookie, out file, logger);

            //if (!result.Equals(Success))
            //    return result;

            //if (!DocumentFileGenerator.CreateNewDocument(docFile, metaTags,docType,location))
            //    return "Document File Creation Failed";

            //if (!SharePointFileHandler.CreateNewFile(docFile.File.Name+docType.FileType.FileExtension, groupName, location,cookie, logger))
            //    return "Uploading File to SharePoint failed";

            //return Success;
            throw new NotImplementedException();
        }

        /// <summary>
        /// commit changes to sharepoint but maintain checkout for further editing
        /// </summary>
        /// <param name="groupName"></param>
        /// <param name="fileName"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static string CommitChanges(string groupName, string fileName,Cookie cookie, ILogger logger)
        {
            if (!SharePointFileHandler.UpdateExistingFile(fileName, groupName, AppDomain.CurrentDomain.BaseDirectory + LocalPath,cookie, logger))
                return "Uploading File to SharePoint failed";

            return Success;
        }

        /// <summary>
        /// checks out and opens a file from sharepoint
        /// </summary>
        /// <param name="groupName"></param>
        /// <param name="fileName"></param>
        /// <param name="checkout"></param>
        /// <param name="cookie"></param>
        /// <param name="file"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static string CheckoutDocument(string groupName, string fileName, bool checkout,Cookie cookie, out string file, ILogger logger)
        {
            byte[] byteArray = SharePointFileHandler.GetExistingFile(fileName, groupName, AppDomain.CurrentDomain.BaseDirectory+LocalPath,checkout,cookie, logger);

            if (byteArray == null)
            {
                file = null;
                return "Could Not read from SharePoint";
            }
            string filePath = string.Format("{0}/{1}", AppDomain.CurrentDomain.BaseDirectory+ LocalPath, fileName);
            string directory = Path.GetDirectoryName(filePath);
            
            if (directory != null && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            System.IO.File.WriteAllBytes(filePath, byteArray);

            if (!System.IO.File.Exists(filePath))
            {
                file = null;
                return "Could Not Write File to disk";
            }

            file = string.Format("{0}/{1}", LocalPath, fileName);
            return Success;
        }

        /// <summary>
        /// discards the checkout and deletes the local copy
        /// </summary>
        /// <param name="groupName"></param>
        /// <param name="fileName"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static string DiscardCheckoutAndDeleteLocalFile(string groupName, string fileName,Cookie cookie, ILogger logger)
        {

            string filePath = string.Format("{0}/{1}", AppDomain.CurrentDomain.BaseDirectory + LocalPath, fileName);

            if (!SharePointFileHandler.DiscardCheckout(fileName, groupName,cookie, logger))
                return "Could Not Check in file";

            if (!System.IO.File.Exists(filePath))
                return Success;

            try
            {
                System.IO.File.Delete(filePath);
            }
            catch (Exception)
            {
                return "Could Not Delete File";
            }

            return Success;
        }

        /// <summary>
        /// checkin document changes
        /// </summary>
        /// <param name="groupName"></param>
        /// <param name="fileName"></param>
        /// <param name="description"></param>
        /// <param name="email"></param>
        /// <param name="cookie"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static string CheckInDocumentChangesWithDescription(string groupName, string fileName, string description,string email,Cookie cookie, ILogger logger)
        {
            string filePath = string.Format("{0}/{1}", AppDomain.CurrentDomain.BaseDirectory + LocalPath, fileName);

            if (!SharePointFileHandler.CheckInWithChangeDescription(fileName, groupName, description, AppDomain.CurrentDomain.BaseDirectory + LocalPath, email,cookie, logger))
                return "Could Not Check File In";

            if (!System.IO.File.Exists(filePath))
                return Success;

            try
            {
                System.IO.File.Delete(filePath);
            }
            catch (Exception)
            {
                return "Could Not Delete File";
            }

            return Success;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inDoc"></param>
        /// <param name="pdf"></param>
        /// <param name="existing"></param>
        /// <param name="cookie"></param>
        /// <param name="doc"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static string PublishDocumentAsPdf(Revision inDoc,FileType pdf,FileType existing,Cookie cookie,out Revision doc, ILogger logger)
        {
            doc = inDoc;
            string location = AppDomain.CurrentDomain.BaseDirectory + LocalPath;
            string file = string.Empty;
            string filename = string.Format("{0}{1}", doc.File.Name, doc.File.Type.FileExtension);
            string result=CheckoutDocument(doc.Meeting.Group.Name,filename,false,cookie,out file, logger);
            if (!result.Equals(Success))
                return result;

            if (!DocumentFileGenerator.ConvertToPdf(location, doc))
                return "could not convert file";

            doc.Status=RevisionStatus.Accepted;
            doc.File.Type = pdf;
            filename = string.Format("{0}{1}", doc.File.Name, pdf.FileExtension);
            if (!SharePointFileHandler.CreateNewFile(filename, doc.Meeting.Group.Name, location, cookie, logger))
                return "Uploading File to SharePoint failed";

            return Success;
        }
    }
}