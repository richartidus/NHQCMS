using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Contains document type information on IMS document types
    /// </summary>
    public class ImsDocumentType:DocumentType
    {

        /// <summary>
        /// Contains document type information on IMS document types
        /// </summary>
        protected ImsDocumentType() : base()
        {
        }

        /// <summary>
        /// Contains document type information on IMS document types
        /// </summary>
        /// <param name="name">Name of the document type</param>
        public ImsDocumentType(string name) : base(name, false)
        {
        }
    }
}
