using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.App.Web.Controllers
{
    public class TestController : CmsController
    {
        public TestController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "id")]
        public ActionResult Index(int id)
        {
            return View();
        }

        [HttpGet]
        public PartialViewResult GetPartial()
        {
            var publishedFileCollections = new List<FileCollection>();
            var draftFileCollections = new List<FileCollection>();
            var tdlCat = GetRepository<Domain.Models.Group>().GetTdlCat();

            var sharePointWebService = new SharePointWebService(GetSharePointContext());
            var containerWeb = sharePointWebService.GetGroupWeb(tdlCat);
            containerWeb.Context.Load(containerWeb.Lists);
            containerWeb.Context.ExecuteQuery();
            var publishedLists = containerWeb.Lists.Where(list => list.BaseTemplate == 15002);

            var draftLists = new List<List>();
            GetRepository<DocumentOwner>().Get().AsParallel().ForAll(
                owner =>
                {
                    try
                    {
                        var context = GetSharePointContext();
                        var localService = new SharePointWebService(context);
                        var documentOwnerWeb = localService.GetDocumentOwnerWeb(owner);
                        context.Load(documentOwnerWeb, web => web.Lists);
                        context.ExecuteQuery();
                        draftLists.AddRange(documentOwnerWeb.Lists.Where(list => list.Title.Contains(tdlCat.Name)));
                    }
                    catch (InvalidOperationException)
                    {
                    }
                });

            publishedLists.AsParallel().ForAll(
                publishedList =>
                {
                    publishedList.Context.Load(publishedList.RootFolder.Files);
                    publishedList.Context.ExecuteQuery();
                    publishedFileCollections.Add(publishedList.RootFolder.Files);
                });

            draftLists.AsParallel().ForAll(
                list =>
                {
                    list.Context.Load(list.RootFolder.Files);
                    list.Context.ExecuteQuery();
                    draftFileCollections.Add(list.RootFolder.Files);
                });

            var allPublishedFiles = new List<File>();
            foreach (var fileCollection in publishedFileCollections)
            {
                allPublishedFiles.AddRange(fileCollection);
            }

            var allDraftFiles = new List<File>();
            foreach (var fileCollection in draftFileCollections)
            {
                allDraftFiles.AddRange(fileCollection);
            }

            var allPublishedFileNames = allPublishedFiles.Select(file => file.Name).ToList();
            var allDraftFileNames = allDraftFiles.Select(file => file.Name).ToList();

            var allRevisions = GetRepository<Revision>()
                .UnderlyingDbSet()
                .Where(revision => revision.Document.Group.Id == 3)
                .Include(revision => revision.DraftFile)
                .Include(revision => revision.DraftFile.Type)
                .Include(revision => revision.PublishedFile)
                .Include(revision => revision.PublishedFile.Type)
                .Include(revision => revision.PublishedOriginalFile)
                .Include(revision => revision.PublishedOriginalFile.Type);

            var viewModels = new List<RevisionFileState>();
            var matchingIds = new List<int>();
            foreach (var revision in allRevisions)
            {
                var revisionFileState = new RevisionFileState
                {
                    Id = revision.Id,
                    HasDraftDatabase = revision.DraftFile != null,
                    HasPublishedDatabase = revision.PublishedFile != null,
                    HasPublishedOriginalDatabase = revision.PublishedOriginalFile != null
                };

                if (revision.DraftFile != null && allDraftFileNames.Contains(revision.DraftFile.FullFileName))
                {
                    revisionFileState.HasDraftFile = true;
                    allDraftFileNames.Remove(revision.DraftFile.FullFileName);
                }

                if (revision.PublishedFile != null && allPublishedFileNames.Contains(revision.PublishedFile.FullFileName))
                {
                    revisionFileState.HasPublishedFile = true;
                    allPublishedFileNames.Remove(revision.PublishedFile.FullFileName);
                }

                if (revision.PublishedOriginalFile != null && allPublishedFileNames.Contains(revision.PublishedOriginalFile.FullFileName))
                {
                    revisionFileState.HasPublishedOriginalFile = true;
                    allPublishedFileNames.Remove(revision.PublishedOriginalFile.FullFileName);
                }

                if ((revisionFileState.HasDraftDatabase && revisionFileState.HasDraftFile == false)
                    || (revisionFileState.HasPublishedDatabase && revisionFileState.HasPublishedFile == false)
                    || (revisionFileState.HasPublishedOriginalDatabase && revisionFileState.HasPublishedOriginalFile == false))
                {
                    matchingIds.Add(revision.Id);
                    viewModels.Add(revisionFileState);
                }
            }

            allRevisions = allRevisions.Where(revision => matchingIds.Contains(revision.Id));
            var listed = allRevisions.ToList();

            foreach (var listedItem in listed)
            {
                var associatedViewModel = viewModels.Single(vm => vm.Id == listedItem.Id);
                associatedViewModel.DocumentNumber = listedItem.DocumentNumberForRevision;
                associatedViewModel.DocumentId = listedItem.Document.Id;
            }

            var viewModel = new RevisionFileStatesViewModel
            {
                FileStates = viewModels,
                RemainingDraftFiles = allDraftFileNames,
                RemainingPublishedFiles = allPublishedFileNames
            };

            return PartialView("_RevisionFileStateResults", viewModel);
        }
    }
}