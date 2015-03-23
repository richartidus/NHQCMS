using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for searching of documents
    /// </summary>
    public class DocumentSearchController : SearchControllerBase<PaperSearchViewModel,PaperSearchHitViewModel,Paper>
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork">Unit of work controller will use</param>
        public DocumentSearchController(UnitOfWork unitOfWork) : base(unitOfWork) { }
        
        protected override string MainSearchViewName
        {
            get { return "Papers"; }
        }

        protected override string ResultsParialViewName
        {
            get { return "_PaperResultsPartial"; }
        }

        protected override void PopulateConcreteViewModelSpecificProperties()
        {
            PopulateDocumentTypesSelectList();
        }
        
        /// <summary>
        /// Populates the document types select list
        /// </summary>
        private void PopulateDocumentTypesSelectList()
        {
            ViewModel.Types =
                new SelectList(GetRepository<DocumentType>().Get().Where(t => t.GetType() == typeof(PaperDocumentType)), "Id",
                    "Name");
        }

        /// <summary>
        /// Converts paper domain model into paper search view model
        /// </summary>
        /// <param name="paper"></param>
        /// <returns></returns>
        protected override  PaperSearchHitViewModel ConvertToSearchHitViewModel(Paper paper)
        {
            return new PaperSearchHitViewModel()
            {
                Id = paper.Id,
                Title = paper.Title,
                DateSubmitted = paper.GetLatestRevision().ApprovedDate != null ? paper.GetLatestRevision().ApprovedDate.Value.Date : DateTime.MinValue,
                DocumentType = paper.Type.Name,
                MeetingSubmitted = paper.GetLatestRevision().Meeting.Number.ToString(),
                MeetingSubmittedId = paper.GetLatestRevision().Meeting.Id,
                SubmittingNation = paper.Originator.Abbreviation,
                Classification = paper.GetLatestRevision().Classification.Name

            };
        }

        /// <summary>
        /// Builds specification to search for papers in database
        /// </summary>
        /// <returns></returns>
        protected override Specification<Paper> BuildSearchSpecificationFromViewModel()
        {
            var specificationBuilder = new SpecificationBuilder<Paper>();

            if (!string.IsNullOrEmpty(ViewModel.Title))
            {
                specificationBuilder.AddAnd(p => p.Title.ToLower().Contains(ViewModel.Title.ToLower()));
            }
            if (ViewModel.MeetingId != null)
            {
                specificationBuilder.AddAnd(p => p.GetPublishedRevisions().Any(r => r.Meeting.Id == ViewModel.MeetingId));
            }
            if (ViewModel.OriginatorId != null)
            {
                specificationBuilder.AddAnd(p => p.Originator.Id == ViewModel.OriginatorId);
            }
            if (ViewModel.TypeId != null)
            {
                specificationBuilder.AddAnd(p => p.Type.Id == ViewModel.TypeId);
            }

            var specification = specificationBuilder.ToSpecification();
            return specification;
        }
    }
}