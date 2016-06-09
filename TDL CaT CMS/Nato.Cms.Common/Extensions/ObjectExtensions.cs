using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common.Extensions
{
    /// <summary>
    /// Extensions for the <see cref="object"/> class.
    /// </summary>
    public static class ObjectExtensions
    {
        /// <summary>
        /// Ensures that an object is not null.
        /// </summary>
        /// <param name="argument">Argument to ensure is not null.</param>
        /// <param name="argumentName">Name of the argument.</param>
        public static void EnsureNotNull(this object argument, string argumentName)
        {
            if (argument == null)
            {
                throw new ArgumentNullException(argumentName);
            }
        }
    }
}
