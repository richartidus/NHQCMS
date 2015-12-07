using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    public static class HyperlinkIdProvider
    {
        /// <summary>
        /// Used to get random Id's for the hyperlinks. Hyperlink Id's cannot start with a number
        /// </summary>
        /// <param name="maxSize">length of the random string</param>
        /// <returns>A random Id for use with the hyperlink</returns>
        public static string GetUniqueHyperlinkId(int maxSize)
        {
            char[] chars = new char[52];
            chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            byte[] data = new byte[1];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetNonZeroBytes(data);
                data = new byte[maxSize];
                crypto.GetNonZeroBytes(data);
            }
            StringBuilder result = new StringBuilder(maxSize);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }

            return result.ToString();
        }
    }
}
