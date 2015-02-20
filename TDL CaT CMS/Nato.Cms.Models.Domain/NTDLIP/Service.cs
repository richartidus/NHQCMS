namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class Service: DataStoreEntityBase<Service,int>
    {
        public string Name { get; private set; }

        protected Service() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public Service(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}
