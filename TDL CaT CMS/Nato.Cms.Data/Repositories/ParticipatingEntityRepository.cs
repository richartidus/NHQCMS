using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public IEnumerable<TPartcipatingEntity> Get<TPartcipatingEntity>() where TPartcipatingEntity : ParticipatingEntity
        {
            return m_DbContext.Set<TPartcipatingEntity>().ToList();
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Db context of repository will use</param>
        public ParticipatingEntityRepository(CmsDbContext dbContext)
            : base(dbContext)
        {

        }
    }
}
