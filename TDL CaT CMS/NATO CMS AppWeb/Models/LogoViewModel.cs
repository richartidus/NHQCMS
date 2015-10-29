using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Responsible for handling new logos from the <see cref="Group"/>
    /// </summary>
    public class LogoViewModel
    {
        /// <summary>
        /// If of the <see cref="Group"/> that the logo is being uploaded for
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// The image returned from the view
        /// </summary>
        public HttpPostedFileBase Image { get; set; }
        
        /// <summary>
        /// List of file types that are allowed to be returned from the view
        /// </summary>
        private List<string> m_listOfAcceptableFileTypes = new List<string>
            {
                "image/gif",
                "image/jpeg",
                "image/pjpeg",
                "image/png"
            };

        /// <summary>
        /// The maximum length a file name can be
        /// </summary>
        private const uint m_maximumFileNameLength = 100;

        /// <summary>
        /// IsValid that the image is valid
        /// </summary>
        /// <returns>True if the image is valid</returns>
        public bool IsValid()
        {
            return Image.InputStream != null
                   && m_listOfAcceptableFileTypes.Contains(Image.ContentType)
                   && Image.FileName.Length < m_maximumFileNameLength;
        }
    }
}
