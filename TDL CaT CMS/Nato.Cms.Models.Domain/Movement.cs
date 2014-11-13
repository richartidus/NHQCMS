
namespace Nato.Cms.Models.Domain
{
    public class Movement : DataStoreEntityBase<Movement, int>
    {
        public string Name { get; set; }
        public bool Active { get; set; }
        public int Order { get; set; }
        public bool AllowVote { get; set; }

        protected Movement(){ }

        public Movement(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}