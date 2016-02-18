using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    /// <summary>
    /// Extension methods for the Image class.
    /// </summary>
    /// <remarks>Based on this Stack Overflow answer: http://stackoverflow.com/a/15261265 </remarks>
    public static class ImageExtensions
    {
        /// <summary>
        /// Gets the MIME type for the image.
        /// </summary>
        /// <param name="image">The image the extension method is for.</param>
        /// <returns>The MIME type of the image as a string.</returns>
        public static string GetMimeType(this Image image)
        {
            return image.RawFormat.GetMimeType();
        }

        /// <summary>
        /// Gets the MIME type from an ImageFormat.
        /// </summary>
        /// <param name="imageFormat">The image format to get the MIME type of.</param>
        /// <returns>The MIME type of the image as a string.</returns>
        private static string GetMimeType(this ImageFormat imageFormat)
        {
            var imageDecoders = ImageCodecInfo.GetImageDecoders();
            return imageDecoders.First(codec => codec.FormatID == imageFormat.Guid).MimeType;
        }
    }
}
