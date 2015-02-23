namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class Category : DataStoreEntityBase<Category, int>
    {
        public string Name { get; private set; }

        protected Category() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public Category(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}
