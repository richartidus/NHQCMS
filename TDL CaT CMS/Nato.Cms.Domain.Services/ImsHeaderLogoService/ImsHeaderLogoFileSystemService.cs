using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using File = System.IO.File;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService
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
        private const int HeaderMaxWidth = 1820;

        /// <summary>
        /// The path to the IMS header logo images on the file system.
        /// </summary>
        private readonly string _imsHeaderLogoPath;

        /// <summary>
        /// Repository to use when accessing IMS Header Logo data.
        /// </summary>
        private readonly GenericRepository<ImsHeaderLogo> _imsHeaderLogoRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoFileSystemService"/> class.
        /// </summary>
        /// <param name="imsHeaderLogoRepository">Repository to use when accessing IMS Header Logo data.</param>
        /// <param name="imsHeaderLogoPath">Path to the IMS header logo images on the file system.</param>
        public ImsHeaderLogoFileSystemService(
            GenericRepository<ImsHeaderLogo> imsHeaderLogoRepository,
            string imsHeaderLogoPath)
        {
            _imsHeaderLogoRepository = imsHeaderLogoRepository;
            _imsHeaderLogoPath = imsHeaderLogoPath;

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
        /// Creates and stores a new <see cref="ImsHeaderLogo"/>  image file.
        /// </summary>
        /// <param name="fileName">The name of the file.</param>
        /// <param name="imageFile">Stream containing the image to use for the logo.</param>
        public void CreateImsHeaderLogo(string fileName, Stream imageFile)
        {
            var processedLogoImage = ProcessImageStream(imageFile);
            StoreLogoImageFile(processedLogoImage, fileName);
        }

        /// <summary>
        /// Updates an existing <see cref="ImsHeaderLogo"/>  image file.
        /// </summary>
        /// <param name="fileName">Name of the file to update.</param>
        /// <param name="imageFile">Image file to update with.</param>
        /// <exception cref="FileNotFoundException">Thrown if the file to update cannot be updated.</exception>
        public void UpdateImsHeaderLogo(string fileName, Stream imageFile)
        {
            if (File.Exists(GetLogoImageFilePath(fileName)))
            {
                CreateImsHeaderLogo(fileName, imageFile);
            }
            else
            {
                throw new FileNotFoundException(nameof(fileName), "Provided image path does not exist.");
            }
        }

        /// <summary>
        /// Removes an IMS Header Logo from the database and disk
        /// </summary>
        /// <param name="imsHeaderLogo">The object to delete</param>
        /// <param name="fileSystem">Item responsible for removing items from the disk</param>
        public void DeleteImsHeaderLogo(ImsHeaderLogo imsHeaderLogo, IFileSystem fileSystem)
        {
            _imsHeaderLogoRepository.Delete(imsHeaderLogo.Id);
            fileSystem.Delete(string.Format("{0}/{1}", _imsHeaderLogoPath, imsHeaderLogo.ImageFileName));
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
                processedImage = ConstrainImageSize(inputImage, HeaderMaxWidth, HeaderMaxWidth / 2);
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

        /// <summary>
        /// Gets the full path to a logo image.
        /// </summary>
        /// <param name="logoImageFileName">The file name of the logo image.</param>
        /// <returns>The full path for the logo image file name.</returns>
        private string GetLogoImageFilePath(string logoImageFileName)
        {
            return Path.Combine(_imsHeaderLogoPath, logoImageFileName);
        }

        /// <summary>
        /// Stores the passed image in the header logo folder on the file system.
        /// </summary>
        /// <param name="logoImage">The image to store.</param>
        /// <param name="fileName">The name of the file.</param>
        private void StoreLogoImageFile(Image logoImage, string fileName)
        {
            var targetFilePath = GetLogoImageFilePath(fileName);
            logoImage.Save(targetFilePath, ImageFormat.Png);
        }

        /// <summary>
        /// Ensures that the logo image directory exists. Creates if it does not.
        /// </summary>
        private void EnsureLogoDirectory()
        {
            Directory.CreateDirectory(_imsHeaderLogoPath);
        }
    }
}
