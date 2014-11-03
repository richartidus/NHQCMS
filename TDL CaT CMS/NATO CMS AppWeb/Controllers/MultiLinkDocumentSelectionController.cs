using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class MultiLinkDocumentSelectionController:Controller
    {
        /// <summary>
        /// private vars for connecting to the repositories
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        public MultiLinkDocumentSelectionController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        [HttpPost]
        public PartialViewResult GetDocumentsList(int? docTypeId, int? configItemId, int? meetingId,int? classificationId,int groupId)
        {
            var files = _repositoryFacade.DocFileRepository.Get().Where(f=>f.Meeting.GroupId.Equals(groupId));
            IEnumerable<DocumentFile> tempfiles;
            if (docTypeId != null)
            {
                tempfiles = files.Where(f => f.DocTypeId.Equals(docTypeId));
                files = tempfiles;
            }
            if (configItemId != null)
            {
                tempfiles = files.Where(f => f.ConfigItemId.Equals(configItemId));
                files = tempfiles;
            }
            if (meetingId != null)
            {
                tempfiles = files.Where(f => f.MeetingId.Equals(meetingId));
                files = tempfiles;
            }
            if (classificationId != null)
            {
                tempfiles = files.Where(f => f.ClassificationId.Equals(classificationId));
                files = tempfiles;
            }
            LinkDocumentsListModel model = new LinkDocumentsListModel();
            model.Files = files.ToList();
            return PartialView("../DocumentGeneration/_LinkDocumentsListPartial", model);
        }

        [HttpPost]
        public JsonResult IsMultiLinkSelected(string id)
        {
            return Json(id.Equals(DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.MultipleDocument)));
        }

        [HttpPost]
        public PartialViewResult PopulateInitialViewModel(int groupId)
        {
            MultiLinkDocumentsViewModel model = new MultiLinkDocumentsViewModel
            {
                DocTypes = _repositoryFacade.DocTypeRepository.Get().ToList(),
                Items = _repositoryFacade.ConfigItemRepository.Get().Where(ci => ci.GroupId.Equals(groupId)).ToList(),
                Meetings = _repositoryFacade.MeetingRepository.Get().Where(m => m.GroupId.Equals(groupId)).ToList(),
                Classifications = _repositoryFacade.ClassificationRepository.Get().ToList()
            };
            return PartialView("../DocumentGeneration/_MultiLinkDocumentSelectionPartial",model);
        }
    }
}