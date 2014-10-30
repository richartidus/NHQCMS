using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// class for representing how a document number's components are ordered when creating a new document
    /// </summary>
    public class DocumentNumberComponentOrdering:DataStoreEntityBase<DocumentNumberComponentOrdering, int>
    {
        
        public List<string> OrderList
        {
            get
            {
                return Order.Split('|').ToList();
            }
            set
            {
                StringBuilder builder = new StringBuilder();
                value.ForEach(v=>builder.Append(v+"|"));
                Order = builder.ToString().Remove(builder.ToString().Length - 1);
            }
        }

        public string Order { get; private set; }

        [ForeignKey("DocumentType")]
        public int DocTypeId { get; private set; }

        protected DocumentNumberComponentOrdering() {}

        public DocumentNumberComponentOrdering(List<string> order,int docType, int id = default(int)) : base(id)
        {
            OrderList = order;
            DocTypeId = docType;
        }

        public virtual DocumentType DocumentType { get; set; }
    }
}
