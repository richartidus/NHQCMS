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
            LinkDocumentsListModel model = new LinkDocumentsListModel {Files = files.ToList()};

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
                Classifications = _repositoryFacade.ClassificationRepository.Get().ToList(),
                NewMl = true,
                NewMlNumber = _repositoryFacade.MultiLinkDocumentsRepository.Get().Select(ml=>ml.MlNumberId).Distinct().Count()+1,
            };
            return PartialView("../DocumentGeneration/_MultiLinkDocumentSelectionPartial",model);
        }

        [HttpPost]
        public PartialViewResult AddSelectedFileToDocumentsLinkList(int fileId)
        {
            DocumentGenerationViewModel model = (DocumentGenerationViewModel) Session["model"];
            DocumentFile file = _repositoryFacade.DocFileRepository.Get(fileId);
            if (model.DocumentLink == null)
                model.DocumentLink = new List<DocumentFile> {file};
            else if(!model.DocumentLink.Exists(f=>f.Id.Equals(file.Id)))
                model.DocumentLink.Add(file);

            Session["model"] = model;

            return PartialView("../DocumentGeneration/_LinkedDocumentsListView",new LinkDocumentsListModel{Files = model.DocumentLink});
        }

        [HttpPost]
        public PartialViewResult RemoveFileFromDocumentsLinkList(int fileId)
        {
            DocumentGenerationViewModel model = (DocumentGenerationViewModel)Session["model"];
            model.DocumentLink.RemoveAll(f => f.Id.Equals(fileId));

            Session["model"] = model;

            return PartialView("../DocumentGeneration/_LinkedDocumentsListView", new LinkDocumentsListModel { Files = model.DocumentLink });
        }

        [HttpPost]
        public PartialViewResult GetMlNumberList(int? docTypeId, int? configItemId, int? meetingId, int? classificationId, int groupId)
        {
            var linkNumbers = _repositoryFacade.MultiLinkDocumentsRepository.Get().Where(ml => ml.ChangeProp.DocFile.Meeting.GroupId.Equals(groupId)).GroupBy(ml=>ml.MlNumberId).Select(grp=>grp.First());
            IEnumerable<MultiLinkDocuments> tempfiles;
            if (docTypeId != null)
            {
                tempfiles = linkNumbers.Where(f=>f.ChangeProp.DocFile.DocTypeId.Equals(docTypeId));
                linkNumbers = tempfiles;
            }
            if (configItemId != null)
            {
                tempfiles = linkNumbers.Where(f => f.ChangeProp.DocFile.ConfigItemId.Equals(configItemId));
                linkNumbers = tempfiles;
            }
            if (meetingId != null)
            {
                tempfiles = linkNumbers.Where(f => f.ChangeProp.DocFile.MeetingId.Equals(meetingId));
                linkNumbers = tempfiles;
            }
            if (classificationId != null)
            {
                tempfiles = linkNumbers.Where(f => f.ChangeProp.DocFile.ClassificationId.Equals(classificationId));
                linkNumbers = tempfiles;
            }


            var docs = linkNumbers.Select(ConvertToListModel);

            return PartialView("../DocumentGeneration/_LinkNumbersListPartial", docs);
        }

        private LinkNumbersViewModel ConvertToListModel(MultiLinkDocuments doc)
        {
            LinkNumbersViewModel model = new LinkNumbersViewModel
            {
                MlNumber=doc.MlNumberId,
                FirstDocName=doc.ChangeProp.DocFile.Name,
            };
            return model;
        }
    }
}