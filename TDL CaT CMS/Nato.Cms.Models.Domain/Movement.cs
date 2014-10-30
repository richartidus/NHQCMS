
namespace Nato.Cms.Models.Domain
{
    public class Movement : DataStoreEntityBase<Movement, int>
    {
        public string Name { get; set; }

        protected Movement(){ }

        public Movement(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}