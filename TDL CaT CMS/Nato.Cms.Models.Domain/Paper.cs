using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain.Exceptions;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a paper within the CMS
    /// </summary>
    public class Paper : Document
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originator">Originator of paper</param>
        /// <param name="type">Type of paper</param>
        /// <param name="id">Database id of paper</param>
        public Paper(string documentNumberBase, DocumentOwner originator, PaperDocumentType type,
            int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {            
            
        }

        public Revision NewRevision(Meeting meetingRaisedAt,Classification classification, Releasability releasability)
        {
            CheckIsRevisable(meetingRaisedAt);
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() + 1 : 0;
            var newRevision = new Revision(newRevisionNumber, meetingRaisedAt, classification, releasability);
            Revisions.Add(newRevision);          
            return newRevision;
        }

        private void CheckIsRevisable(Meeting meetingToBeRaisedAt)
        {
            if (HasDraft())
            {
               throw new CannotReviseDocumentException("The document already has a document in the draft/pending process"); 
            }
            if (GetRevision(0) != null)
            {
                if (!NewRevisionMeetingSameAsRevisionZero(meetingToBeRaisedAt))
                {
                   throw new CannotReviseDocumentException("Can only revise a document during the same meeting"); 
                }
            }

        }

        private bool NewRevisionMeetingSameAsRevisionZero(Meeting meetingToBeRaisedAt)
        {
            return meetingToBeRaisedAt.Equals(GetRevision(0).Meeting);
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
            get
            {
                
                return IsMigratedPaper() ? DocumentNumberBase : string.Format("{0}{1}", DocumentNumberBase, Title);
            }
        }
       
        /// <summary>
        /// Old CMDB documents migrated into the CMS have the title set to the document number.  If they're equal it's an old document
        /// </summary>
        /// <returns></returns>
        private bool IsMigratedPaper()
        {
            return Title == DocumentNumberBase;
        }
    }


}
