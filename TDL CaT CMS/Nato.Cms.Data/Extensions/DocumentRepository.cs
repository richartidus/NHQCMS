using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extendsions methods targeting <see cref="GenericRepositories"/> of type <see cref="Document"/> 
    /// </summary>
    public static class DocumentRepository
    {
        /// <summary>
        ///Returns publisehd documents of specified type for a given group
        /// </summary>
        /// <param name="group"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static IEnumerable<Document> GetAllPublishedDocumentsOfTypeForGroup(this GenericRepository<Document>repository,int groupId, int typeId)
        {
            var publishedGroupDocuments = repository.Get(
                document => document.Revisions.FirstOrDefault().Meeting.GroupId == groupId
                && document.DocTypeId == typeId
                && document.Revisions.Count() > 0
                );
            publishedGroupDocuments = publishedGroupDocuments
                .Where(document => document.GetPublishedRevisions().Count() > 0
               );

            return publishedGroupDocuments;
        }
    }
}
