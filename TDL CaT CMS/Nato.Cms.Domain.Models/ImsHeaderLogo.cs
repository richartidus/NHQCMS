using System;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represent an IMS header logo choice for use in document generation when using a template.
    /// </summary>
    public class ImsHeaderLogo : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum number of characters allowed in the DisplayName property.
        /// </summary>
        public const int MAX_DISPLAY_NAME_LENGTH = 50;

        /// <summary>
        /// The maximum length allowed for a filename on Windows and NTFS.
        /// </summary>
        public const int MAX_FILENAME_LENGTH = 260;

        /// <summary>
        /// Member variable for <see cref="DisplayName"/>.
        /// </summary>
        private string m_displayName;

        /// <summary>
        /// Member variable for <see cref="ImageFileName"/>.
        /// </summary>
        private string m_imageFileName;

        public ImsHeaderLogo(int id)
            : base(id)
        {
        }

        public ImsHeaderLogo()
        {
        }

        /// <summary>
        /// The ID of the ImsDocumentType associated with this logo.
        /// Needed for EF mappings; should not be used in code.
        /// </summary>
        public int ImsDocumentTypeId { get; set; }

        /// <summary>
        /// The name for the header which will be shown in drop-down lists.
        /// </summary>
        public string DisplayName
        {
            get
            {
                return m_displayName;
            }

            set
            {
                var trimValue = value.Trim();

                if (string.IsNullOrWhiteSpace(trimValue))
                {
                    throw new ArgumentException("DisplayName cannot be null or whitespace.");
                }

                if (trimValue.Length > MAX_DISPLAY_NAME_LENGTH)
                {
                    throw new ArgumentException(
                        $"DisplayName cannot exceed {MAX_DISPLAY_NAME_LENGTH} characters.");
                }

                m_displayName = trimValue;
            }
        }

        /// <summary>
        /// The file name of the image file containing the header on the file system.
        /// </summary>
        public string ImageFileName
        {
            get
            {
                return m_imageFileName;
            }

            set
            {
                // Don't trim ImageFileName, filenames can start/end with whitespace.
                if (value.Length > MAX_FILENAME_LENGTH)
                {
                    throw new ArgumentException(
                        string.Format("ImageFileName cannot exceed {0} characters.", MAX_FILENAME_LENGTH));
                }

                m_imageFileName = value;
            }
        }

        /// <summary>
        /// The IMS document type the logo is for.
        /// </summary>
        public virtual ImsDocumentType ImsDocumentType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the header can only be used on draft documents.
        /// </summary>
        public bool DraftHeader { get; set; }
    }
}
