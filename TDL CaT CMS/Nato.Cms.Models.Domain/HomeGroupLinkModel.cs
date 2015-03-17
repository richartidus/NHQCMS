using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.Models.Domain
{
    public class HomeGroupLinkModel
    {
        /// <summary>
        /// Id of the link
        /// </summary>
        public int Id { get; set; }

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
