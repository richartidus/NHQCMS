using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;
using File = System.IO.File;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoService
{
    /// <summary>
    /// Service for working with IMS Header Logos.
    /// </summary>
    public class ImsHeaderLogoFileSystemService : IImsHeaderLogoFileService
    {
        /// <summary>
        /// Maximum width of a header image in pixels.
        /// </summary>
        /// <remarks>1820px is the width of an A4 document at Word's default PPI of 220.</remarks>
        private const int HEADER_MAX_WIDTH = 1820;

        /// <summary>
        /// The path to the IMS header logo images on the file system.
        /// </summary>
        private readonly string m_imsHeaderLogoPath;

        /// <summary>
        /// Repository to use when accessing IMS Header Logo data.
        /// </summary>
        private readonly GenericRepository<ImsHeaderLogo> m_imsHeaderLogoRepository;

        /// <summary>
        /// Creates a new service for working with IMS Header Logos.
        /// </summary>
        /// <param name="imsHeaderLogoRepository">Repository to use when accessing IMS Header Logo data.</param>
        /// <param name="imsHeaderLogoPath">Path to the IMS header logo images on the file system.</param>
        public ImsHeaderLogoFileSystemService(
            GenericRepository<ImsHeaderLogo> imsHeaderLogoRepository,
            string imsHeaderLogoPath)
        {
            m_imsHeaderLogoRepository = imsHeaderLogoRepository;
            m_imsHeaderLogoPath = imsHeaderLogoPath;

            EnsureLogoDirectory();
        }

        /// <summary>
        /// Gets the stream of an IMS header logo image.
        /// </summary>
        /// <param name="headerLogo">The IMS header logo to get stream of.</param>
        /// <returns>Image stream of the passed IMS header logo.</returns>
        public Stream GetImsHeaderLogoStream(ImsHeaderLogo headerLogo)
        {
            var imageFileLocation = GetLogoImageFilePath(headerLogo.ImageFileName);
            return File.Open(imageFileLocation, FileMode.Open);
        }

        /// <summary>
        /// Gets header logos for an IMS document type.
        /// </summary>
        /// <param name="documentType">The IMS document type to get the header logos for.</param>
        /// <returns>All header logos for the provided type.</returns>
        public IEnumerable<ImsHeaderLogo> GetImsHeaderLogosForDocumentType(ImsDocumentType documentType)
        {
            return m_imsHeaderLogoRepository.Get()
                .Where(imsHeaderLogo => imsHeaderLogo.ImsDocumentType.Id == documentType.Id);
        }

        /// <summary>
        /// Creates and stores a new IMS header logo.
        /// </summary>
        /// <param name="headerLogo">The new ImsHeaderLogo to save.</param>
        /// <param name="imageFile">Stream containing the image to use for the logo.</param>
        public void CreateImsHeaderLogo(ImsHeaderLogo headerLogo, Stream imageFile)
        {
            using (var transaction = m_imsHeaderLogoRepository.BeginTransaction())
            {
                try
                {
                    EnsureUniqueDisplayName(headerLogo.DisplayName);

                    var processedLogoImage = ProcessImageStream(imageFile);
                    var logoPath = StoreLogoImageFile(processedLogoImage);

                    headerLogo.ImageFileName = Path.GetFileName(logoPath);
                    m_imsHeaderLogoRepository.Save(headerLogo);

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Removes an IMS Header Logo from the database and disk
        /// </summary>
        /// <param name="imsHeaderLogo">The object to delete</param>
        /// <param name="fileSystem">Item responsible for removing items from the disk</param>
        public void DeleteImsHeaderLogo(ImsHeaderLogo imsHeaderLogo, IFileSystem fileSystem)
        {
            m_imsHeaderLogoRepository.Delete(imsHeaderLogo.Id);
            fileSystem.Delete(string.Format("{0}/{1}", m_imsHeaderLogoPath, imsHeaderLogo.ImageFileName));
        }

        /// <summary>
        /// Gets the full path to a logo image.
        /// </summary>
        /// <param name="logoImageFileName">The file name of the logo image.</param>
        /// <returns>The full path for the logo image file name.</returns>
        private string GetLogoImageFilePath(string logoImageFileName)
        {
            return Path.Combine(m_imsHeaderLogoPath, logoImageFileName);
        }

        /// <summary>
        /// Ensures that the display name of a new IMS header logo is unique.
        /// </summary>
        /// <param name="newDisplayName">The name to ensure is unique.</param>
        /// <exception cref="NotUniqueException">Thrown if the display name is already in use.</exception>
        private void EnsureUniqueDisplayName(string newDisplayName)
        {
            if (m_imsHeaderLogoRepository.Get().Any(logo => logo.DisplayName == newDisplayName))
            {
                throw new NotUniqueException("DisplayName", newDisplayName);
            }
        }

        /// <summary>
        /// Stores the passed image in the header logo folder on the file system.
        /// </summary>
        /// <param name="logoImage">The image to store.</param>
        /// <returns>The path to the stored image.</returns>
        private string StoreLogoImageFile(Image logoImage)
        {
            var targetFilePath = GenerateNewLogoPngImageFilePath();
            logoImage.Save(targetFilePath, ImageFormat.Png);

            return targetFilePath;
        }

        /// <summary>
        /// Ensures that the logo image directory exists. Creates if it does not.
        /// </summary>
        private void EnsureLogoDirectory()
        {
            Directory.CreateDirectory(m_imsHeaderLogoPath);
        }

        /// <summary>
        /// Generates a unique path and filename for a new header logo.
        /// </summary>
        /// <returns>The generated path for a new logo.</returns>
        private string GenerateNewLogoPngImageFilePath()
        {
            var imageFileName = string.Format("{0}.png", Guid.NewGuid());
            return GetLogoImageFilePath(imageFileName);
        }

        /// <summary>
        /// Processes an image stream so it meets requirements.
        /// </summary>
        /// <param name="imageStream">The original stream of the image file.</param>
        /// <returns>An Image object that has been processed.</returns>
        private static Image ProcessImageStream(Stream imageStream)
        {
            var processedImage = default(Image);

            ValidateInputImageSize(imageStream);

            using (var inputImage = GetImageFromStream(imageStream))
            {
                processedImage = ConstrainImageSize(inputImage, HEADER_MAX_WIDTH, HEADER_MAX_WIDTH / 2);
            }

            return processedImage;
        }

        /// <summary>
        /// Loads an image using the provided stream.
        /// </summary>
        /// <param name="imageStream">The stream to create the Image from.</param>
        /// <returns>Image object for the passed stream.</returns>
        /// <exception cref="ValidationException">Thrown if the passed stream could not be handled by the Image class.</exception>
        private static Image GetImageFromStream(Stream imageStream)
        {
            var image = default(Image);

            try
            {
                image = Image.FromStream(imageStream);
            }
            catch (ArgumentException)
            {
                throw new ImsHeaderLogoImageException("The provided file is not a supported image file.");
            }

            return image;
        }

        /// <summary>
        /// Ensures that the input image size is not too large.
        /// </summary>
        /// <param name="inputImageStream">The input stream of the image file.</param>
        private static void ValidateInputImageSize(Stream inputImageStream)
        {
            const int MAX_IMAGE_SIZE_IN_MEGABYTES = 5;

            if (inputImageStream.Length > GetMegabytesAsBytes(MAX_IMAGE_SIZE_IN_MEGABYTES))
            {
                throw new ImsHeaderLogoImageException(
                    string.Format("The provided image cannot exceed {0}MB.", MAX_IMAGE_SIZE_IN_MEGABYTES));
            }
        }

        /// <summary>
        /// Converts Megabytes to Bytes.
        /// </summary>
        /// <param name="megabytes">Amount of MB to get as B.</param>
        /// <returns>Bytes of the passed value.</returns>
        private static double GetMegabytesAsBytes(double megabytes)
        {
            const int AMOUNT_PER_UNIT = 1024;

            return megabytes * Math.Pow(AMOUNT_PER_UNIT, 2);
        }

        /// <summary>
        /// Resizes an image to the specified max width/height if necessary. Keeps aspect ratio.
        /// </summary>
        /// <param name="originalImage">The original image to resize.</param>
        /// <param name="maxWidth">The maximum width of the image.</param>
        /// <param name="maxHeight">The maximum height of the image.</param>
        /// <returns>Image that meets the specified height/width requirements.</returns>
        private static Image ConstrainImageSize(Image originalImage, int maxWidth, int maxHeight)
        {
            var targetWidth = originalImage.Width;
            var targetHeight = originalImage.Height;

            if (targetWidth > maxWidth)
            {
                targetWidth = maxWidth;
                targetHeight = originalImage.Height * targetWidth / originalImage.Width;
            }

            if (targetHeight > maxHeight)
            {
                targetHeight = maxHeight;
                targetWidth = originalImage.Width * targetHeight / originalImage.Height;
            }

            var targetBitmap = new Bitmap(targetWidth, targetHeight);
            using (var targetGraphic = Graphics.FromImage(targetBitmap))
            {
                targetGraphic.InterpolationMode = InterpolationMode.HighQualityBicubic;
                targetGraphic.DrawImage(originalImage, 0, 0, targetWidth, targetHeight);
            }

            return targetBitmap;
        }
    }
}
