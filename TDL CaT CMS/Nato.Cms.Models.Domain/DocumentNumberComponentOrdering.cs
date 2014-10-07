using System;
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
        private string _docType;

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
                Order = value.ToString().Remove(value.ToString().Length - 1);
            }
        }

        public string Order { get; private set; }

        public string DocType
        {
            get
            {
                return _docType;
            }
            set
            {
                value = value.Trim();
                if (value == string.Empty)
                {
                    throw new ArgumentException("Document Type");
                }
                _docType = value;
            }
        }

        protected DocumentNumberComponentOrdering() {}

        public DocumentNumberComponentOrdering(List<string> order,string docType, int id = default(int)) : base(id)
        {
            OrderList = order;
            DocType = docType;
        }
    }
}
