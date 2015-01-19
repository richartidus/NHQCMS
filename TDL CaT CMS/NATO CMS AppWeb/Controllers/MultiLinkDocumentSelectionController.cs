using System;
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
        private readonly RepositoryFacade _repositoryFacade;

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public MultiLinkDocumentSelectionController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// get the list of documents
        /// </summary>
        /// <param name="docTypeId"></param>
        /// <param name="configItemId"></param>
        /// <param name="meetingId"></param>
        /// <param name="classificationId"></param>
        /// <param name="endDate"></param>
        /// <param name="groupId"></param>
        /// <param name="startDate"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult GetDocumentsList(int? docTypeId, int? configItemId, int? meetingId,int? classificationId,DateTime? startDate,DateTime? endDate,int groupId)
        {
            //IEnumerable<Document> files = _repositoryFacade.DocumentRepository.Get().Where(f =>_repositoryFacade.FileBaseRepository.Get<FileRevision>()
            //                    .Where(fb => fb.Meeting.GroupId.Equals(groupId)).Select(fb => fb.DocumentId).ToList().Contains(f.Id));
            IEnumerable<FileRevision> files = _repositoryFacade.FileBaseRepository.Get<FileRevision>().Where(f => f.Meeting.GroupId.Equals(groupId));
            int count;
            List<ChangeProposal> changeProposals = null;
            if (configItemId != null)
            {
                changeProposals = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().ToList();
            }
            files = DocumentFilter.FilterDocumentsList(docTypeId, configItemId, meetingId, classificationId, files.ToList(), startDate, endDate, changeProposals, out count);
            LinkDocumentsListModel model = new LinkDocumentsListModel {Files = files.ToList()};

            return PartialView("../DocumentGeneration/_LinkDocumentsListPartial", model);
        }

        /// <summary>
        /// is the current selection a multi link selection
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult IsMultiLinkSelected(string id)
        {
            return Json(id.Equals(DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(DocumentRelevancy.MultipleDocument)));
        }

        /// <summary>
        /// populate the initial view model
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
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
                NewMlNumber = _repositoryFacade.DocumentRepository.Get<MultiLinkDocument>().Select(ml=>ml.MlNumber).Distinct().Count()+1,
                StartDate = new DateTime(),
                EndDate = new DateTime()
            };
            return PartialView("../DocumentGeneration/_MultiLinkDocumentSelectionPartial",model);
        }

        /// <summary>
        /// add files to the linked documents list
        /// </summary>
        /// <param name="fileId"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult AddSelectedFileToDocumentsLinkList(int fileId)
        {
            DocumentGenerationViewModel model = (DocumentGenerationViewModel) Session["model"];
            FileRevision file = _repositoryFacade.FileBaseRepository.Get<FileRevision>(fileId);
            if (model.DocumentLink == null)
                model.DocumentLink = new List<FileRevision> {file};
            else if(!model.DocumentLink.Exists(f=>f.Id.Equals(file.Id)))
                model.DocumentLink.Add(file);

            Session["model"] = model;

            return PartialView("../DocumentGeneration/_LinkedDocumentsListView",new LinkDocumentsListModel{Files = model.DocumentLink});
        }

        /// <summary>
        /// remove a file from the document link list
        /// </summary>
        /// <param name="fileId"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult RemoveFileFromDocumentsLinkList(int fileId)
        {
            DocumentGenerationViewModel model = (DocumentGenerationViewModel)Session["model"];
            model.DocumentLink.RemoveAll(f => f.Id.Equals(fileId));

            Session["model"] = model;

            return PartialView("../DocumentGeneration/_LinkedDocumentsListView", new LinkDocumentsListModel { Files = model.DocumentLink });
        }

        /// <summary>
        /// get the multi link number list
        /// </summary>
        /// <param name="docTypeId"></param>
        /// <param name="configItemId"></param>
        /// <param name="meetingId"></param>
        /// <param name="classificationId"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpPost]
        public PartialViewResult GetMlNumberList(int? docTypeId, int? configItemId, int? meetingId, int? classificationId, int groupId)
        {
            var linkNumbers = _repositoryFacade.DocumentRepository.Get<MultiLinkDocument>().Where(ml => _repositoryFacade.FileBaseRepository.Get<FileRevision>()
                                .Where(fr => fr.Meeting.GroupId.Equals(groupId)).Select(fr => fr.DocumentId).ToList().Contains(ml.Id))
                                .GroupBy(ml => ml.MlNumber).Select(grp => grp.First());
            IEnumerable<MultiLinkDocument> tempfiles;
            //if (docTypeId != null)
            //{
            //    tempfiles = linkNumbers.Where(f=>f.ChangeProp.DocFile.DocTypeId.Equals(docTypeId));
            //    linkNumbers = tempfiles;
            //}
            //if (configItemId != null)
            //{
            //    tempfiles = linkNumbers.Where(f => f.ChangeProp.DocFile.ConfigItemId.Equals(configItemId));
            //    linkNumbers = tempfiles;
            //}
            //if (meetingId != null)
            //{
            //    tempfiles = linkNumbers.Where(f => f.ChangeProp.DocFile.MeetingId.Equals(meetingId));
            //    linkNumbers = tempfiles;
            //}
            //if (classificationId != null)
            //{
            //    tempfiles = linkNumbers.Where(f => f.ChangeProp.DocFile.ClassificationId.Equals(classificationId));
            //    linkNumbers = tempfiles;
            //}


            var docs = linkNumbers.Select(ConvertToListModel);

            return PartialView("../DocumentGeneration/_LinkNumbersListPartial", docs);
        }

        /// <summary>
        /// convert to LinkNumbersViewModel
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        private LinkNumbersViewModel ConvertToListModel(MultiLinkDocument doc)
        {
            LinkNumbersViewModel model = new LinkNumbersViewModel
            {
                MlNumber=doc.MlNumber,
                //FirstDocName=doc.Name,
            };
            return model;
        }
    }
}