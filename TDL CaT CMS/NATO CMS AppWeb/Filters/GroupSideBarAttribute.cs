using Nato.Cms.Data;

using Nato.Cms.Models.Domain;
using Ninject;
using System;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute for passing the group property to the SideBar.
    /// </summary>
    public class GroupSideBarAttribute : ActionFilterAttribute
    {
        private IKernel m_kernel;

        /// <summary>
        /// The name of the property containing the database ID of the group the sidebar is for.
        /// </summary>
        public string IdProperty { get; set; }

        public GroupIdSource SourceType { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="idProperty">The name of the property containing the ID of the group the sidebar is for.</param>
        public GroupSideBarAttribute(string idProperty, GroupIdSource sourceType = GroupIdSource.GroupId)
        {
            IdProperty = idProperty;
            SourceType = sourceType;
            m_kernel = NinjectHelper.GetDbResolverWithTransientScope();
        }

        /// <summary>
        /// Gets the ID from the group property and stores it in TempData so navigation controller can use it later.
        /// </summary>
        /// <param name="filterContext">The context the request is executing in.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var groupIdProperty = filterContext.Controller.ValueProvider.GetValue(IdProperty);

            if (groupIdProperty != null)
            {
                var entityId = Convert.ToInt32(groupIdProperty.AttemptedValue);
                var groupId = default(int);

                switch (SourceType)
                {
                    case GroupIdSource.GroupId:
                        groupId = entityId;
                        break;
                    case GroupIdSource.MeetingId:
                        groupId = GetGroupId_ViaMeeting(entityId);
                        break;
                    case GroupIdSource.ConfigurationItemId:
                        groupId = GetGroupId_ViaConfigurationItemId(entityId);
                        break;
                    case GroupIdSource.ConfigurationItemEditionId:
                        groupId = GetGroupId_ViaConfigurationItemEditionId(entityId);
                        break;
                    case GroupIdSource.DocumentId:
                        groupId = GetGroupId_ViaDocumentFileId(entityId);
                        break;
                    case GroupIdSource.ReportId:
                        groupId = GetGroupId_ViaReportId(entityId);
                        break;
                    case GroupIdSource.MovementId:
                        groupId = GetGroupId_ViaMovementId(entityId);
                        break;
                    case GroupIdSource.ActionItemId:
                        groupId = GetGroupId_ViaActionItemId(entityId);
                        break;
                    case GroupIdSource.VotingPeriodId:
                        groupId = GetGroupId_ViaVotingPeriodId(entityId);
                        break;
                    default:
                        throw new NotImplementedException("The passed group source type has not been implemented.");
                }
                
                filterContext.Controller.TempData["SideBar_GroupId"] = groupId;
            }
            else
            {
                filterContext.Controller.TempData["SideBar_GroupId"] = null;
            }
        }

        private int GetGroupId_ViaVotingPeriodId(int votingPeriodId)
        {
            var votingPeriodRepo = m_kernel.Get<GenericRepository<VotingPeriod>>();
            return votingPeriodRepo.Get(votingPeriodId).Meeting.Group.Id;
        }

        private int GetGroupId_ViaActionItemId(int meetingActionItemId)
        {
            var meetingRepo = m_kernel.Get<GenericRepository<MeetingActionItem>>();
            return meetingRepo.Get(meetingActionItemId).Meeting.GroupId;
        }

        private int GetGroupId_ViaMovementId(int movementId)
        {
            var movementRepo = m_kernel.Get<GenericRepository<Movement>>();
            return movementRepo.Get(movementId).Meeting.Group.Id;
        }

        private int GetGroupId_ViaMeeting(int meetingId)
        {
            var meetingRepo = m_kernel.Get<GenericRepository<Meeting>>();
            return meetingRepo.Get(meetingId).GroupId;
        }

        private int GetGroupId_ViaConfigurationItemId(int configurationItemId)
        {
            var configurationItemRepo = m_kernel.Get<GenericRepository<ConfigurationItem>>();
            return configurationItemRepo.Get(configurationItemId).GroupId;
        }

        private int GetGroupId_ViaConfigurationItemEditionId(int configurationItemEditionId)
        {
            var configurationItemEditionRepo = m_kernel.Get<GenericRepository<ConfigurationItemEdition>>();
            return configurationItemEditionRepo.Get(configurationItemEditionId).ConfigurationItem.GroupId;
        }

        private int GetGroupId_ViaDocumentFileId(int documentId)
        {
            var documentRepo = m_kernel.Get<GenericRepository<Document>>();
            return documentRepo.Get(documentId).SubmittedTo().Id;
        }

        private int GetGroupId_ViaReportId(int reportId)
        {
            var reportRepo = m_kernel.Get<GenericRepository<Report>>();
            return reportRepo.Get(reportId).Meeting.GroupId;
        }
    }
}