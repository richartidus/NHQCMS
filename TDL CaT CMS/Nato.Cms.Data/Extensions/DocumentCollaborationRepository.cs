
using System;
using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for generic repositories of type Document Repository
    /// </summary>
    public static class DocumentCollaborationRepository
    {
        /// <summary>
        /// Gets the active collaboration for the supplied revision
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="revision"></param>
        /// <returns></returns>
        public static DocumentCollaboration GetLatestCollaborationForRevision(this GenericRepository<DocumentCollaboration> repository, Revision revision)
        {
            var activeCollaboration = repository.Get(collaboration => collaboration.Revision.Id==revision.Id)
                .OrderByDescending(collaboration=>collaboration.TargetEndDate)
                .FirstOrDefault();
            return activeCollaboration;
        }
    }
}
