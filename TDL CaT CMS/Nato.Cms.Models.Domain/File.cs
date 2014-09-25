using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a file
    /// </summary>
    public class File:DataStoreEntityBase<File,Guid>
    {
        /// <summary>
        /// Name of the file
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// Location of the file
        /// </summary>
        public Uri Location { get; set; }

        /// <summary>
        /// Time the file was uploaded
        /// </summary>
        public DateTime UploadedTime { get; protected set; }

        /// <summary>
        /// Classification of the file
        /// </summary>
        public Classification Classification { get; set; }

        /// <summary>
        /// Releasability of the file
        /// </summary>
        public Releasability Releasability { get; set; }

        /// <summary>
        /// Status of the document
        /// </summary>
        public FileStatus Status { get; set; }
    }
}
