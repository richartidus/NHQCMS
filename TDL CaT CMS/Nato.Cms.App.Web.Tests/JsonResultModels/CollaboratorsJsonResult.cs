using System;
using System.Collections.Generic;
using Nato.Cms.App.Web.Controllers;

namespace Nato.Cms.App.Web.Tests.JsonResultModels
{
    /// <summary>
    /// Represents a JSON result passed back from the <see cref="CollaborationController.SearchForCollaborator"/> method.
    /// </summary>
    public class CollaboratorsJsonResult
    {
        /// <summary>
        /// The id of the collaborator.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The title of the collaborator.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// The name of the collaborator.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The nation of the collaborator.
        /// </summary>
        public string Nation { get; set; }
    }
}
