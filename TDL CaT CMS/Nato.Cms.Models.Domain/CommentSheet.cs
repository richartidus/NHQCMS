using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class CommentSheet : DataStoreEntityBase<CommentSheet, int>
    {
        public static readonly DateTime MinDateTime = new DateTime(1910, 01, 01, 00, 00, 00);

        #region Model Variables
        
        public int MeetingId { get; private set; }

        public int NationId { get; private set; }

        public int DocId { get; private set; }

        [ForeignKey("ChangeProp")]
        public int ChangePropId { get; private set; }

        public bool Status { get; private set; }

        public DateTime AcceptedDate { get; private set; }

        #endregion

        #region Methods
        protected CommentSheet() { }

        public CommentSheet(int meetingId,int nationId,int docFileId,int changePropId,bool status, int id = default(int)) : base(id)
        {
            MeetingId = meetingId;
            NationId = nationId;
            DocId = docFileId;
            ChangePropId = changePropId;
            Status = status;
            AcceptedDate = MinDateTime;
        }

        public void AcceptCommentSheet()
        {
            AcceptedDate = DateTime.UtcNow;
        }

        #endregion

        #region object links
        public virtual ChangeProposal ChangeProp { get; set; }
        #endregion
    }
}
