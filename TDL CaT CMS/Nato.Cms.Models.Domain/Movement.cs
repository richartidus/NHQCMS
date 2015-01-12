
namespace Nato.Cms.Models.Domain
{
    public class Movement : DataStoreEntityBase<Movement, int>
    {
        public string Name { get; private set; }
        public bool Active { get; private set; }
        public bool AllowVote { get; private set; }
        public int MovementOrder { get; private set; }
        public bool AllowRevisions { get; private set; }
        public bool VoteFrom { get; private set; }

        protected Movement(){ }

        public void ChangeOrder(int order)
        {
            MovementOrder = order;
        }

        public void ChangeAllowRevision(bool status)
        {
            AllowRevisions = status;
        }

        public void ChangeVoteStatus(bool status)
        {
            AllowVote = status;
        }

        public Movement(string name, int order,bool revisable,bool allowVote,bool voteFrom, int id = default(int)) : base(id)
        {
            Name = name;
            MovementOrder = order;
            Active = true;
            AllowRevisions = revisable;
            AllowVote = allowVote;
            VoteFrom = voteFrom;
        }
    }
}