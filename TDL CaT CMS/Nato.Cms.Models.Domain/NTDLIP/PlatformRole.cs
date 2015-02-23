namespace Nato.Cms.Models.Domain.NTDLIP
{
    public class PlatformRole:DataStoreEntityBase<PlatformRole,int>
    {
        public string Name { get; private set; }

        protected PlatformRole() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        public PlatformRole(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}
