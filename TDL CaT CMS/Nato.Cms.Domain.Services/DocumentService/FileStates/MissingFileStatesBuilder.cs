using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.SharePoint;
using Nato.Cms.SharePoint.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using File = Microsoft.SharePoint.Client.File;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.Domain.Services.DocumentService.FileStates
{
    /// <summary>
    /// Builder for creating and populating <see cref="MissingFileStates"/> objects.
    /// </summary>
    public class MissingFileStatesBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to work with SharePoint <see cref="Web"/>s.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// <see cref="Group"/> to build a <see cref="MissingFileStates"/> for.
        /// </summary>
        private Group _group;

        /// <summary>
        /// List of file names that appear in SharePoint published lists for the <see cref="_group"/>.
        /// </summary>
        /// <remarks>Files are removed from this list if they match a <see cref="File"/> in the database.</remarks>
        private IList<string> _publishedFileNames;

        /// <summary>
        /// List of file names that appear in SharePoint draft lists for the <see cref="_group"/>.
        /// </summary>
        /// <remarks>Files are removed from this list if they match a <see cref="File"/> in the database.</remarks>
        private IList<string> _draftFileNames;

        /// <summary>
        /// List of <see cref="RevisionFileState"/>s containing details on files of a <see cref="Revision"/>.
        /// </summary>
        private IList<RevisionFileState> _revisionFileStates;

        /// <summary>
        /// Initializes a new instance of the <see cref="MissingFileStatesBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="sharePointWebService">Service to work with SharePoint <see cref="Web"/>s.</param>
        public MissingFileStatesBuilder(UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
        {
            _unitOfWork = unitOfWork;
            _sharePointWebService = sharePointWebService;
        }

        /// <summary>
        /// Sets the <see cref="Group"/> to build a <see cref="MissingFileStates"/> for.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to find missing files for.</param>
        /// <returns>Updated builder.</returns>
        public MissingFileStatesBuilder SetGroup(Group group)
        {
            _group = group;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="MissingFileStates"/> object.
        /// </summary>
        /// <returns>Built object.</returns>
        public MissingFileStates Build()
        {
            Validate();

            PopulateFileNames();
            PopulateRevisionFileStates();

            return new MissingFileStates
            {
                RevisionsMissingFiles = _revisionFileStates
            };
        }

        /// <summary>
        /// Ensures this builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_group == null)
            {
                throw new BuilderException($"{nameof(SetGroup)} not called or set to null.", nameof(SetGroup));
            }
        }

        /// <summary>
        /// Populates the SharePoint file name variables.
        /// </summary>
        private void PopulateFileNames()
        {
            //var publishedFiles = GetPublishedLists().SelectMany(publishedList => publishedList.GetRootFiles());
            //_publishedFileNames = publishedFiles.Select(file => file.Name).ToList();

            var draftFiles = GetDraftLists().SelectMany(draftList => draftList.GetRootFiles());
            _draftFileNames = draftFiles.Select(file => file.Name).ToList();
        }

        /// <summary>
        /// Gets the SharePoint Published Revision lists for the <see cref="_group"/>.
        /// </summary>
        /// <returns>All Published Revision lists for the <see cref="_group"/>.</returns>
        private IEnumerable<List> GetPublishedLists()
        {
            // Get the SharePoint web for the group.
            var groupWeb = _sharePointWebService.GetGroupWeb(_group);

            // Load all Published Revision type lists from the web.
            var publishedLists = groupWeb.Context.LoadQuery(
                groupWeb.Lists.Where(list => list.BaseTemplate == SharePointListDefinitions.PublishedRevisionsTypeId));
            groupWeb.Context.ExecuteQuery();

            return publishedLists;
        }

        /// <summary>
        /// Gets all SharePoint lists containing draft documents for the <see cref="DocumentOwner"/> entities that have
        /// created <see cref="Document"/>s in the <see cref="_group"/>.
        /// </summary>
        /// <returns>Draft lists for the <see cref="_group"/>.</returns>
        private IEnumerable<List> GetDraftLists()
        {
            var draftLists = new List<List>();

            // Filter to only the group's draft lists.
            var listNamePrefix = $"{_group.Name} Drafts";

            // Get document owners that have published files to the group.
            var participatingDocumentOwners = _group.Documents.Select(document => document.Originator).Distinct();
            foreach (var documentOwner in participatingDocumentOwners)
            {
                try
                {
                    // Get the web containing all draft files for the document owner.
                    //var documentOwnerWeb = _sharePointWebService.GetDocumentOwnerWeb(documentOwner);

                    // Load all lists for the document owner. All lists have to be loaded because .Contains cannot be
                    // used in a ClientContext LoadQuery.
                    //documentOwnerWeb.Context.Load(documentOwnerWeb.Lists);
                    //documentOwnerWeb.Context.ExecuteQuery();

                    // Only add lists for the group.
                    //var documentOwnerDraftLists = documentOwnerWeb.Lists.ToList();
                    //draftLists.AddRange(documentOwnerDraftLists.Where(list => list.Title.StartsWith(listNamePrefix)));
                }
                catch (InvalidOperationException)
                {
                    // Expected. Thrown if a document owner doesn't have any draft lists in SharePoint.
                }
            }

            return draftLists;
        }

        /// <summary>
        /// Populates <see cref="_revisionFileStates"/>.
        /// </summary>
        private void PopulateRevisionFileStates()
        {
            _revisionFileStates = new List<RevisionFileState>();

            foreach (var revision in GetGroupRevisionsWithFiles())
            {
                var revisionFileState = new RevisionFileState
                {
                    Revision = revision
                };

                // Do we have a draft file in the database?
                if (revisionFileState.HasDraftDatabase)
                {
                    // Check if document has a draft file within the database. If it does, check if it has a matching file
                    // within SharePoint.
                    if (_draftFileNames.Contains(SharePointFilenameValidator.GetValidSharePointFilename(revision.DraftFile.FullFileName)))
                    {
                        revisionFileState.HasDraftSharePointFile = true;
                    }

                    // Is the revision approved?
                    if (revision.Status == RevisionStatus.Approved)
                    {
                        // Check if document has a published file within the database. If it does, check if it has a matching
                        // file within SharePoint.
                        if (revisionFileState.HasPublishedDatabase
                            && _publishedFileNames.Contains(SharePointFilenameValidator.GetValidSharePointFilename(revision.PublishedFile.FullFileName)))
                        {
                            revisionFileState.HasPublishedSharePointFile = true;
                        }
                    }
                }

                // Check if any of the above checks had a missing file. If any of them did, add this model to the
                // results since it is missing at least 1 file.
                if (revisionFileState.IsMissingFiles())
                {
                    _revisionFileStates.Add(revisionFileState);
                }
            }
        }

        /// <summary>
        /// Gets <see cref="Revision"/> entities for the <see cref="_group"/>. Only includes a <see cref="Revision"/>
        /// if it has at least one <see cref="Domain.Models.File"/> entity associated with it.
        /// </summary>
        /// <returns>Filtered list of revisions.</returns>
        private IEnumerable<Revision> GetGroupRevisionsWithFiles()
        {
            // Query revisions for the group.
            var revisionsQuery = _unitOfWork.GetRepository<Revision>()
                .UnderlyingDbSet()
                .Where(revision => revision.Document.Group.Id == _group.Id);

            // Include File navigation properties as they will be needed in future queries (this prevents database
            // querying for each file in each revision).
            revisionsQuery = revisionsQuery
                .Include(revision => revision.DraftFile)
                .Include(revision => revision.DraftFile.Type)
                .Include(revision => revision.PublishedFile)
                .Include(revision => revision.PublishedFile.Type)
                .Include(revision => revision.PublishedOriginalFile)
                .Include(revision => revision.PublishedOriginalFile.Type);

            return revisionsQuery;
        }
    }
}
