namespace Nato.Cms.Domain.Models
{
    public class HomeGroupLinkModel : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomeGroupLinkModel"/> class.
        /// </summary>
        /// <param name="id">Id of the item in the database</param>
        public HomeGroupLinkModel(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeGroupLinkModel"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected HomeGroupLinkModel()
            : this(default(int))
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
