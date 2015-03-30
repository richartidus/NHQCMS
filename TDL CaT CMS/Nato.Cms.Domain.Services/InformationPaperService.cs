using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Service for information papers
    /// </summary>
    public class InformationPaperService
    {

        private UnitOfWork m_unitOfWork;
        private ClientContext m_sharePointContext;


        public InformationPaperService(UnitOfWork unitOfWork,ClientContext sharePointContext)
        {
            m_unitOfWork = unitOfWork;
            m_sharePointContext = sharePointContext;
        }

        /// <summary>
        /// Returns the next document number
        /// </summary>
        /// <returns></returns>
        public string NextDocumentNumber(Meeting meeting, DocumentOwner originator)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Generates a new document model
        /// </summary>
        /// <param name="document">Details of the document to create</param>
        public GenerateDocumentResult GenerateNew(DocumentModel document)
        {
            throw new NotImplementedException();
        }

    }
}
