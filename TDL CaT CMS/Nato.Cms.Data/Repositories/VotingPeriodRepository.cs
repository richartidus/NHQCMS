using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    public class VotingPeriodRepository:EntityFrameworkRepositoryBase<VotingPeriod,int>,IVotingPeriodRepository
    {
        public VotingPeriodRepository(CmsDbContext dbContext) : base(dbContext) { }

        /// <summary>
        /// get the voting periods associated with a group
        /// </summary>
        /// <param name="group"></param>
        public IEnumerable<VotingPeriod> Get(Group group)
        {
            return Get().Where(m => m.Meeting.GroupId.Equals(group.Id));
        }
    }
}
