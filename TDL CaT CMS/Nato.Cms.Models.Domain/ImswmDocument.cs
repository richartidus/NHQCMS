using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an IMSWM document
    /// </summary>
    public class ImswmDocument:ImsDocument
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected ImswmDocument()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originatingUser">User that created the document</param>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        /// <param name="year">Year document was generated</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        public ImswmDocument(int year, Group targetSubstructure, User originatingUser, string documentNumberBase,
            DocumentOwner originator, DocumentType type, int id = default(int)):base(year,targetSubstructure,originatingUser,documentNumberBase,originator,type,id)
        {

        }
    }
}
