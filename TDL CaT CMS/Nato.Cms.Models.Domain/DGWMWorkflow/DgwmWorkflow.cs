using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.DGWMWorkflow
{
    /// <summary>
    /// An object representing the workflow for a document within the DGWM cycle
    /// </summary>
    public class DgwmWorkflow : DataStoreEntityBase
    {
        /// <summary>
        /// The document that the workflow has been created for
        /// </summary>
        public ImsDocument Document { get; private set; }

        /// <summary>
        /// An enumerable object of reviewers that are to review the document
        /// </summary>
        public virtual ICollection<DgwmDocumentReviewLine> ReviewerLines { get; set; }

        /// <summary>
        /// Create a new workflow, providing the document that the workflow is for
        /// </summary>
        /// <param name="document">Document to create the new workflow for</param>
        public DgwmWorkflow(ImsDocument document)
        {
            if (document == null)
            {
             throw new ArgumentNullException("document", "Document cannot be null");
            }

            if (document.Id == 0)
            {
                throw new ArgumentException("Document has not yet been created.");
            }
            Document = document;
        }

        /// <summary>
        /// Retrieve an existing workflow from the database
        /// </summary>
        /// <param name="id">Id of the workflow, to retrieve it from the database</param>
        public DgwmWorkflow(int id) : base(id)
        { }

        /// <summary>
        /// Increase a reviewer's order in the list of reviewer lines
        /// </summary>
        /// <param name="reviewLineId">Id of the user to increase order for</param>
        public void IncreaseReviewerOrder(int reviewLineId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Lower a reviewer's order in the list of reviewer lines
        /// </summary>
        /// <param name="reviewLineId">Id of the user to lower order for</param>
        public void DecreaseReviewerOrder(int reviewLineId)
        {
            throw new NotImplementedException();
        }


    }
}
