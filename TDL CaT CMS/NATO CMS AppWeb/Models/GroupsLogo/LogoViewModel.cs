using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.GroupsLogo
{
    /// <summary>
    /// Responsible for handling new logos from the <see cref="Group"/>
    /// </summary>
    public class LogoViewModel
    {
        /// <summary>
        /// Id of the <see cref="Group"/> that the logo is being uploaded for
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// The image returned from the view
        /// </summary>
        [Display(Name = "Groups Logo Image")]
        public HttpPostedFileBase Image { get; set; }

        /// <summary>
        /// List of file types that are allowed to be returned from the view
        /// </summary>
        internal Dictionary<string, string> m_listOfAcceptableFileTypes = new Dictionary<string, string>
            {
                {"image/gif",   ".gif"},
                {"image/jpeg",  ".jpg"},
                {"image/pjpeg", ".jpeg"},
                {"image/png",   ".png"}
            };

        /// <summary>
        /// The maximum length a file name can be
        /// </summary>
        private const uint m_maximumFileNameLength = 100;

        /// <summary>
        /// 2 Megabyte is 2097152 Bytes
        /// </summary>
        private int m_maximumFileSize = 2097152;

        /// <summary>
        /// IsValid that the image is valid
        /// </summary>
        /// <returns>True if the image is valid</returns>
        public bool IsValid()
        {
            return m_listOfAcceptableFileTypes.Keys.Contains(Image.ContentType)
                   && Image.FileName.Length < m_maximumFileNameLength
                   && Image.ContentLength < m_maximumFileSize;
        }
    }
}
