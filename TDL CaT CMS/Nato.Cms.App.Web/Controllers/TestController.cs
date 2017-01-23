using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.ServiceModel.Configuration;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Ninject.Infrastructure.Language;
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
        public ActionResult Index()
        {
            var fileCollections = new List<FileCollection>();
            var tdlCat = GetRepository<Domain.Models.Group>().GetTdlCat();

            var sharePointWebService = new SharePointWebService(GetSharePointContext());
            var containerWeb = sharePointWebService.GetGroupWeb(tdlCat);
            var publishedLists = containerWeb.Context.LoadQuery(containerWeb.Lists.Where(list => list.BaseTemplate == 15002));
            containerWeb.Context.ExecuteQuery();

            foreach (var publishedList in publishedLists)
            {
                containerWeb.Context.Load(publishedList.RootFolder.Files);
                fileCollections.Add(publishedList.RootFolder.Files);
            }

            containerWeb.Context.ExecuteQuery();

            var allFiles = new List<File>();
            foreach (var fileCollection in fileCollections)
            {
                allFiles.AddRange(fileCollection);
            }

            var allFileNames = allFiles.Select(file => file.Name).ToList();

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
            foreach (var revision in allRevisions)
            {
                var viewModel = new RevisionFileState
                {
                    DocumentNumber = revision.Id.ToString(),
                    HasDraftDatabase = revision.DraftFile != null,
                    HasPublishedDatabase = revision.PublishedFile != null,
                    HasPublishedOriginalDatabase = revision.PublishedOriginalFile != null
                };

                if (revision.PublishedFile != null && allFileNames.Contains(revision.PublishedFile.FullFileName))
                {
                    viewModel.HasPublishedFile = true;
                    allFileNames.Remove(revision.PublishedFile.FullFileName);
                }

                if (revision.PublishedOriginalFile != null && allFileNames.Contains(revision.PublishedOriginalFile.FullFileName))
                {
                    viewModel.HasPublishedOriginalFile = true;
                    allFileNames.Remove(revision.PublishedOriginalFile.FullFileName);
                }

                viewModels.Add(viewModel);
            }

            return View(viewModels);
        }
    }
}