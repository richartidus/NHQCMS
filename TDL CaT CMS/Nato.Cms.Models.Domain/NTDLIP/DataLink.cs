using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class DataLink : DataStoreEntityBase<DataLink, int>
    {
        public string Name { get; private set; }

        [ForeignKey("Category")]
        public int? CategoryId { get; private set; }

        protected DataLink() { }

        public DataLink(string name, int? catId, int id = default(int)) : base(id)
        {
            Name = name;
            CategoryId = catId;
        }

        public DataLinkCategory Category { get; set; }
    }
}
