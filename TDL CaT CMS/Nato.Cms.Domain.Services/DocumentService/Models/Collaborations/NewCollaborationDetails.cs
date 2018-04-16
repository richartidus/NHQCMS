using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Services.DocumentService.Models.Collaborations
{
    /// <summary>
    /// Class representing the details for a new collaboration.
    /// </summary>
    public class NewCollaborationDetails
    {
        /// <summary>
        /// Gets or sets the end date of the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the revision to be collaborated on.
        /// </summary>
        public Revision Revision { get; set; }

        /// <summary>
        /// Gets or sets the collaborators of the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public IEnumerable<Collaborator> Collaborators { get; set; } = new List<Collaborator>();

        /// <summary>
        /// Gets or sets the user making the request.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Gets or sets the optional message to send to the collaborators.
        /// </summary>
        public string Message { get; set; }
    }
}
