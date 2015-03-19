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
    /// Contains extension methods for generic repositories of type <see cref="VotingPeriod"/> 
    /// </summary>
    public static class VotingPeriodRepository
    {

        /// <summary>
        /// Extends 
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        public static IEnumerable<VotingPeriod> Get(this GenericRepository<VotingPeriod> repository, Group group)
        {
            return repository.Get(m => m.Meeting.GroupId.Equals(group.Id));
        }
    }
}
