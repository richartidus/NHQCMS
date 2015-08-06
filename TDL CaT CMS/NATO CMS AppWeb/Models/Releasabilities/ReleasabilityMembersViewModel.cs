using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    public class ReleasabilityMembersViewModel
    {
        /// <summary>
        /// List of communities. This is not stored in the actual model.
        /// </summary>
        public IEnumerable<CheckableListTableViewModel> CommunitiesList { get; set; }

        /// <summary>
        /// List of nations. This is not stored in the actual model.
        /// </summary>
        public IEnumerable<LinkedCheckableListTableViewModel> NationsList { get; set; }

        public ReleasabilityMembersViewModel()
        {
            CommunitiesList = new List<CheckableListTableViewModel>();
            NationsList = new List<LinkedCheckableListTableViewModel>();
        }
    }
}