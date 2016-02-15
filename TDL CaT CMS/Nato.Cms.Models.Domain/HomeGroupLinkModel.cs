namespace Nato.Cms.Models.Domain
{
    public class HomeGroupLinkModel : DataStoreEntityBase
    {
        protected HomeGroupLinkModel()
            : this(default(int))
        {
        }

        public HomeGroupLinkModel(int id = default(int))
            : base(id)
        {
        }

        public int HomeGroupModelID { get; set; }

        /// <summary>
        /// The display text of the link
        /// </summary>
        public string DisplayText { get; set; }

        /// <summary>
        /// The URL the link will redirect to
        /// </summary>
        public string RedirectLink { get; set; }
    }
}
