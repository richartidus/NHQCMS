using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a paper within the CMS
    /// </summary>
    public class Paper:Document
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originator">Originator of paper</param>
        /// <param name="type">Type of paper</param>
        /// <param name="id">Database id of paper</param>
        public Paper(DocumentOwner originator,PaperDocumentType type, int id = default(int)):base(originator,type,id)
        {
           
        }

        /// <summary>
        /// Parameterless constructor for EF lazy loading.
        /// </summary>
        protected Paper() : base() { }

        /// <summary>
        /// Unique document number for the paper
        /// </summary>
        public override string DocumentNumber
        {
            get { throw new NotImplementedException(); }
        }
    }

    
}
