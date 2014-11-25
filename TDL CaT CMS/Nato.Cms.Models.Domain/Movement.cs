
namespace Nato.Cms.Models.Domain
{
    public class Movement : DataStoreEntityBase<Movement, int>
    {
        public string Name { get; private set; }
        public bool Active { get; private set; }
        public int Order { get; set; }
        public bool AllowVote { get; set; }
        public int MovementOrder { get; private set; }

        protected Movement(){ }

        public void ChangeOrder(int order)
        {
            MovementOrder = order;
        }

        public Movement(string name, int order, int id = default(int)) : base(id)
        {
            Name = name;
            MovementOrder = order;
        }
    }
}