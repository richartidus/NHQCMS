using System;

namespace Nato.Cms.Domain.Services.DocumentService.Exceptions
{
    public class PublishedPdfNotFoundException : Exception
    {
        public PublishedPdfNotFoundException(string message) : base(message) { }
    }
}
