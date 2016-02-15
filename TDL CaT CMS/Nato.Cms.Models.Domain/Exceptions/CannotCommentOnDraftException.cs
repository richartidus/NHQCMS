using System;
using System.Runtime.Serialization;

namespace Nato.Cms.Models.Domain.Exceptions
{
    [Serializable]
    public class CannotCommentOnDraftException : Exception
    {
        // For guidelines regarding the creation of new exception types, see
        // http://msdn.microsoft.com/library/default.asp?url=/library/en-us/cpgenref/html/cpconerrorraisinghandlingguidelines.asp
        // and
        // http://msdn.microsoft.com/library/default.asp?url=/library/en-us/dncscol/html/csharp07192001.asp
        public CannotCommentOnDraftException()
        {
        }

        public CannotCommentOnDraftException(string message)
            : base(message)
        {
        }

        public CannotCommentOnDraftException(string message, Exception inner)
            : base(message, inner)
        {
        }

        protected CannotCommentOnDraftException(
            SerializationInfo info, 
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
