using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models
{
    public class HomeGroupModel : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomeGroupModel"/> class.
        /// </summary>
        public HomeGroupModel(int id = default(int))
            : base(id)
        {
            QuickLinks = new List<HomeGroupLinkModel>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeGroupModel"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected HomeGroupModel()
            : this(default(int))
        {
        }

        /// <summary>
        /// The id of the group owner of the Home page.
        /// Null is assumed as the Home page for the application
        /// </summary>
        public int? GroupId { get; set; }

        /// <summary>
        /// The group that the page belongs to.
        /// </summary>
        public virtual Group Group { get; set; }

        /// <summary>
        /// Header content of the home page
        /// </summary>
        [Display(Name = "Message Header")]
        public string WelcomeMessageHeader { get; set; }

        /// <summary>
        /// Main content of the home page
        /// </summary>
        [Display(Name = "Message Body")]
        public string WelcomeMessage { get; set; }

        /// <summary>
        /// List of quick links for the home page
        /// </summary>
        [Display(Name = "Quick Links")]
        public virtual ICollection<HomeGroupLinkModel> QuickLinks { get; set; }

        /// <summary>
        /// Create a new Home Model
        /// </summary>
        /// <param name="group">Group to be attributed to the Home Model</param>
        /// <returns>New Home Group Model</returns>
        public static HomeGroupModel CreateInstance(Group group = null)
        {
            var newModel = new HomeGroupModel()
            {
                WelcomeMessageHeader = "Welcome",
                WelcomeMessage = "Welcome to the landing page",
                Group = (group == null) ? null : group,
                QuickLinks = new List<HomeGroupLinkModel>()
            };

            if (group == null)
            {
                newModel.GroupId = null;
            }
            else
            {
                newModel.GroupId = group.Id;
            }

            return newModel;
        }
    }
}
