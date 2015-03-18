using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for retrieving partcipating entites
    /// </summary>
    public class DocumentOwnerRepository:EntityFrameworkRepositoryBase<DocumentOwner>, IDocumentOwnerRepository
    {
        /// <summary>
        /// Returns all participating entities 
        /// </summary>
        /// <typeparam name="TPartcipatingEntity"></typeparam>
        /// <returns></returns>
        public IEnumerable<TPartcipatingEntity> Get<TPartcipatingEntity>(bool includeArchive =false) where TPartcipatingEntity : DocumentOwner
        {
            return context.Set<TPartcipatingEntity>().Where(entity => entity.Archived == includeArchive).ToList();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">Db context of repository will use</param>
        public DocumentOwnerRepository(CmsDbContext context)
            : base(context)
        {

        }

        /// <summary>
        /// Retrieves participating entity matching the supplied Id
        /// </summary>
        /// <typeparam name="TParticipatingEntitycipatingEntity"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception">Thrown when participating entity found cannot be cast to specified type</exception>
        public TParticipatingEntitycipatingEntity Get<TParticipatingEntitycipatingEntity>(int id) where TParticipatingEntitycipatingEntity : DocumentOwner
        {
            var entity = base.Get(id);
            return (TParticipatingEntitycipatingEntity) entity;
        }
    }
}
