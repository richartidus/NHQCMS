using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class MultiLinkDocumentSelectionController:CmsController
    {
        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public MultiLinkDocumentSelectionController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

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
            ////IEnumerable<Document> files = _repositoryFacade.DocumentRepository.Get().Where(f =>_repositoryFacade.FileBaseRepository.Get<FileRevision>()
            ////                    .Where(fb => fb.Meeting.GroupId.Equals(groupId)).Select(fb => fb.DocumentId).ToList().Contains(f.Id));
            //IEnumerable<Revision> files = _repositoryFacade.RevisionRepository.Get().Where(f => f.Meeting.GroupId.Equals(groupId));
            //int count;
            //List<ChangeProposal> changeProposals = null;
            //if (configItemId != null)
            //{
            //    changeProposals = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().ToList();
            //}
            //files = DocumentFilter.FilterDocumentsList(docTypeId, configItemId, meetingId, classificationId, files.ToList(), startDate, endDate, changeProposals, out count);
            //LinkDocumentsListModel model = new LinkDocumentsListModel {Files = files.ToList()};

            //return PartialView("../DocumentGeneration/_LinkDocumentsListPartial", model);
            throw new NotImplementedException();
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
            //MultiLinkDocumentsViewModel model = new MultiLinkDocumentsViewModel
            //{
                //DocTypes = _repositoryFacade.DocumentTypeRepository.Get().ToList(),
            //    Items = _repositoryFacade.ConfigItemRepository.Get().Where(ci => ci.GroupId.Equals(groupId)).ToList(),
            //    Meetings = _repositoryFacade.MeetingRepository.Get().Where(m => m.GroupId.Equals(groupId)).ToList(),
            //    Classifications = _repositoryFacade.ClassificationRepository.Get().ToList(),
            //    NewMl = true,
            //    NewMlNumber = _repositoryFacade.DocumentRepository.Get<MultiDocumentGroup>().Select(ml=>ml.GroupNumber).Distinct().Last()+1,
            //    StartDate = new DateTime(),
            //    EndDate = new DateTime()
            //};
            //return PartialView("../DocumentGeneration/_MultiLinkDocumentSelectionPartial",model);
            throw new NotImplementedException();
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
            Revision file = GetRepository<Revision>().Get(fileId);
            if (model.DocumentLink == null)
                model.DocumentLink = new List<Revision> {file};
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
            //List<MultiDocumentGroup> linkNumbers = (from ml in _repositoryFacade.DocumentRepository.Get<MultiDocumentGroup>()
            //                                       join fr in _repositoryFacade.RevisionRepository.Get() on ml.Id equals fr.DocumentId
            //        where fr.Meeting.GroupId.Equals(groupId) group ml by ml.GroupNumber into m select m.First()).ToList();

            //IEnumerable<MultiDocumentGroup> tempfiles;
            //if (docTypeId != null)
            //{
            //    tempfiles = linkNumbers.Where(f=>f.DocumentTypeId.Equals(docTypeId));
            //    linkNumbers = tempfiles.ToList();
            //}
            //if (configItemId != null)
            //{
            //    tempfiles = linkNumbers.Where(f => f.ConfigurationItemId.Equals(configItemId));
            //    linkNumbers = tempfiles.ToList();
            //}
            //if (meetingId != null)
            //{
            //    tempfiles = (from f in linkNumbers
            //                 join fr in _repositoryFacade.RevisionRepository.Get() on f.Id equals fr.DocumentId
            //        where fr.MeetingId.Equals(meetingId) select f).DistinctBy(f=>f.GroupNumber);
            //    linkNumbers = tempfiles.ToList();
            //}
            //if (classificationId != null)
            //{
            //    tempfiles = (from f in linkNumbers
            //                 join fr in _repositoryFacade.RevisionRepository.Get() on f.Id equals fr.DocumentId
            //                 where fr.ClassificationId.Equals(classificationId) select f);
            //    linkNumbers = tempfiles.ToList();
            //}

            //List<Revision> names = (from l in linkNumbers
            //                        join fr in _repositoryFacade.RevisionRepository.Get() on l.Id equals fr.DocumentId
            //    where fr.RevisionNumber.Equals(0) select fr).ToList();

            //List<LinkNumbersViewModel> docs = linkNumbers.Select(l=>ConvertToListModel(l,names.First(n=>n.DocumentId.Equals(l.Id)).File.Name)).ToList();

            //return PartialView("../DocumentGeneration/_LinkNumbersListPartial", docs);
            throw new NotImplementedException();
        }

        /// <summary>
        /// convert to LinkNumbersViewModel
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        private LinkNumbersViewModel ConvertToListModel(MultiDocumentGroup doc, string name)
        {
            LinkNumbersViewModel model = new LinkNumbersViewModel
            {
                MlNumber=doc.Number,
                //FirstDocName=doc.Name,
                FirstDocName = name
            };
            return model;
        }
    }
}