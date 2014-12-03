using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;
namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Additional functionality an repository for participating entities 
    /// </summary>
    public interface IParticipatingEntityRepository:IBasicRepository<ParticipatingEntity,int>
    {
        
        /// <summary>
        /// Returns all partcipating entities of matching type
        /// </summary>
        /// <typeparam name="TPartcipatingEntity">Fileter for Partcipating entity</typeparam>
        /// <returns></returns>
        IEnumerable<TPartcipatingEntity> Get<TPartcipatingEntity>() where TPartcipatingEntity : ParticipatingEntity;

    }
}
