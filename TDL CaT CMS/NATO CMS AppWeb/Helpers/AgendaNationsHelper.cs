using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Helpers
{
    public class AgendaNationsHelper
    {
        /// <summary>
        /// Public property for the unit of work
        /// </summary>
        public UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Constructor for the Agenda Nations Helper
        /// </summary>
        /// <param name="unitOfWork"></param>
        public AgendaNationsHelper(UnitOfWork unitOfWork)
        {
            if(unitOfWork != null)
            {
                UnitOfWork = unitOfWork;
            }
            else
            {
                throw new ArgumentNullException("unitOfWork", "Unit Of Work cannot be null.");
            }
        }

        /// <summary>
        /// Carry over the Associated (Except and Included) Nations for a Record of Meeting Action, 
        /// Using the old Meeting Action Item and the new Meeting Action Item
        /// </summary>
        /// <param name="oldMeetingActionItem">Old Meeting Action Item, containing a reference to the old Nations associated</param>
        /// <param name="newMeetingActionItem">New Meeting Action Item, used for providing an ID to the new Nation association</param>
        public void CarryOverRecordOfMeetingActionItemsNations(MeetingActionItem oldMeetingActionItem, MeetingActionItem newMeetingActionItem)
        {
            var actionItemNationsRepo = UnitOfWork.GetRepository<ActionItemNations>();
            var associatedNations = actionItemNationsRepo.Get(n => n.MeetingActionItemId == oldMeetingActionItem.Id);

            foreach (var nation in associatedNations)
            {
                var actionItemNation = new ActionItemNations
                {
                    IsIncluded = nation.IsIncluded,
                    NationId = nation.NationId,
                    MeetingActionItemId = newMeetingActionItem.Id,
                };
                actionItemNationsRepo.Save(actionItemNation);
            }

        }
    }
}