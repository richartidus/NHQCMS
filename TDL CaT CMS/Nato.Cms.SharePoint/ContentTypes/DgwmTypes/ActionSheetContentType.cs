using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.DgwmTypes
{
   public class ActionSheetContentType : DgwmRevisionContentType
    {
       /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID = "0x0101002CB337AF6B7D4E628A727A3A36DB9ABD00241C2A64FB3D4FEABDD18ABD20ADF342";

        /// <summary>
        /// The signature block shown at the bottom of the document.
        /// </summary>
       public string SignatureBlock
       {
           set { ListItemAllFields["SignatureBlock"] = value; }
       }

       /// <summary>
       /// The name of the action officer associated with the document.
       /// </summary>
       public string ActionOfficerName
       {
           set { ListItemAllFields["ActionOfficerName"] = value; }
       }

       /// <summary>
       /// The name of the originator associated with the document.
       /// </summary>
       public string Originator
       {
           set { ListItemAllFields["Originator"] = value; }
       }

       /// <summary>
       /// The name of the addressee associated with the document
       /// </summary>
       public string Addressee
       {
           set { ListItemAllFields["Addressee"] = value; }
       }

       /// <summary>
       /// A list of users that have seen the document
       /// </summary>
       public string SeenBy
       {
           set { ListItemAllFields["SeenBy"] = value; }
       }

       /// <summary>
       /// A list of users who agree on the document
       /// </summary>
       public string ConcurrenceBy
       {
           set { ListItemAllFields["ConcurrenceBy"] = value; }
       }

       /// <summary>
       /// A list of users who have provided input on the document
       /// </summary>
       public string InputFrom
       {
           set { ListItemAllFields["InputFrom"] = value; }
       }


       public ActionSheetContentType(File sharepointFile) : base(sharepointFile, CONTENT_TYPE_ID)
       {

       }
    }
}
