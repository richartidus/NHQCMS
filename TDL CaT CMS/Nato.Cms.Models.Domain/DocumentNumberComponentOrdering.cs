using System.Collections.Generic;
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
        
        protected DocumentNumberComponentOrdering() {}

        public DocumentNumberComponentOrdering(List<string> order, int id = default(int)) : base(id)
        {
            OrderList = order;
        }

        
    }
}
