using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public interface IDocumentNumberGenerator
    {
        // TODO: Add overload taking in document details
        string GetNumber();

        string GetDocumentNumberForRevision();
    }
}
