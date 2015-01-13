using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional functionality an repository for participating entities 
    /// </summary>
    public interface IParticipatingEntityRepository:IBasicRepository<ParticipatingEntity,int>
    {
        
        /// <summary>
        /// Returns all partcipating entities of matching type
        /// </summary>
        /// <typeparam name="TParticipatingEntitycipatingEntity">Fileter for Partcipating entity</typeparam>
        /// <returns></returns>
        IEnumerable<TParticipatingEntitycipatingEntity> Get<TParticipatingEntitycipatingEntity>(bool includeArchive = false) where TParticipatingEntitycipatingEntity : ParticipatingEntity;

        /// <summary>
        /// Returns participating entity with matching id as the specified type.
        /// Throws exception when cast is not possible
        /// </summary>
        /// <typeparam name="TParticipatingEntitycipatingEntity">Filter for Partcipating entity</typeparam>
        /// <returns></returns>
       TParticipatingEntitycipatingEntity Get<TParticipatingEntitycipatingEntity>(int id) where TParticipatingEntitycipatingEntity : ParticipatingEntity;

    }
}
