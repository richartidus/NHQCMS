using System;
using System.Runtime.Serialization;

namespace Nato.Cms.App.Web.Models.Editors.MatrixTable
{
    /// <summary>
    /// Exception thrown when the number of items in a row of a matrix table is not the same as the number of header columns.
    /// </summary>
    [Serializable]
    public class RowColumnMismatchException : Exception
    {
        public RowColumnMismatchException()
        {
        }

        public RowColumnMismatchException(string message)
            : base(message)
        {
        }

        public RowColumnMismatchException(string message, Exception inner)
            : base(message, inner)
        {
        }

        protected RowColumnMismatchException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
