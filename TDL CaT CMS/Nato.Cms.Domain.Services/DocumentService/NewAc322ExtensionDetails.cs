using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Contains the details of a new AC322 that needs to be generated
    /// </summary>
    public class NewAc322ExtensionDetails : NewAc322Details
    {
        /// <summary>
        /// Id of the base AC322 Document
        /// </summary>
        public int BaseDocumentId { get; set; }
    }
}
