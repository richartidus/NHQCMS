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
    public class ParticipatingEntityRepository:EntityFrameworkRepositoryBase<ParticipatingEntity,int>, IParticipatingEntityRepository
    {
        /// <summary>
        /// Returns all participating entities 
        /// </summary>
        /// <typeparam name="TPartcipatingEntity"></typeparam>
        /// <returns></returns>
        public IEnumerable<TPartcipatingEntity> Get<TPartcipatingEntity>(bool includeArchive =false) where TPartcipatingEntity : ParticipatingEntity
        {
            return m_DbContext.Set<TPartcipatingEntity>().Where(entity => entity.Archived == includeArchive).ToList();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Db context of repository will use</param>
        public ParticipatingEntityRepository(CmsDbContext dbContext)
            : base(dbContext)
        {

        }

        /// <summary>
        /// Retrieves participating entity matching the supplied Id
        /// </summary>
        /// <typeparam name="TParticipatingEntitycipatingEntity"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception">Thrown when participating entity found cannot be cast to specified type</exception>
        public TParticipatingEntitycipatingEntity Get<TParticipatingEntitycipatingEntity>(int id) where TParticipatingEntitycipatingEntity : ParticipatingEntity
        {
            var entity = base.Get(id);
            return (TParticipatingEntitycipatingEntity) entity;
        }
    }
}
