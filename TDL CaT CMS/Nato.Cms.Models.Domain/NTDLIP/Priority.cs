namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class Priority:DataStoreEntityBase<Priority,int>
    {
        public string Name { get; private set; }

        protected Priority() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public Priority(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}
