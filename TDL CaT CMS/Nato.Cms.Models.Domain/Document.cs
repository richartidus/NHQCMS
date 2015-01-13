using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents Documents
    /// </summary>
    public class Document : DataStoreEntityBase<Document, int>
    {
        /// <summary>
        /// Type of the document
        /// </summary>
        [ForeignKey("DocType")]
        public int DocTypeId { get; private set; }

       
        [ForeignKey("Source")]
        public int OriginatorId { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected Document() { }

        /// <summary>
        /// Constructor
        /// </summary>

        /// <param name="docTypeId"></param>
        /// <param name="id">Datastore id of the file</param>
        /// <param name="nationId"></param>
        public Document(int docTypeId, int nationId,  int id = default(int)): base(id)
        {
            DocTypeId = docTypeId;
            OriginatorId = nationId;    
        }
        
        public virtual DocumentType DocType { get; set; }

        public virtual ParticipatingEntity Source { get; set; }
    }
}
