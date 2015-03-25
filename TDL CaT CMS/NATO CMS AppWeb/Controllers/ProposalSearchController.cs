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
    /// Controller responsible for searching change proposals
    /// </summary>
    public class ProposalSearchController : SearchControllerBase<ChangeProposalSearchViewModel,ChangeProposalSearchHitViewModel,ChangeProposal>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        public ProposalSearchController(UnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        protected override string MainSearchViewName
        {
            get { return "ChangeProposals"; }
        }

        protected override string ResultsParialViewName
        {
            get { return "_ChangeProposalResultsPartial"; }
        }

        /// <summary>
        /// Returns editions for matching id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult GetEditionsForConfigurationItem(int id)
        {
            var editions =
                GetRepository<ConfigurationItemEdition>()
                    .Get(ed => ed.ConfigurationItemId == id)
                    .OrderBy(ed => ed.StatusOrder);

            var dropDownData = editions.Select(ed => new { ed.Id, ed.Name });

            return Json(dropDownData, JsonRequestBehavior.AllowGet);
        }


        protected override void PopulateConcreteViewModelSpecificProperties()
        {
            ViewModel.ConfigurationItems = new SelectList(
                 GetRepository<ConfigurationItem>().Get(c => c.Group.Id == Group.Id).OrderBy(c => c.CiOrder), "Id", "Name");
            ViewModel.Sections = new SelectList(GetRepository<Section>().Get().OrderBy(s => s.MovementOrder), "Id", "Name");
        }


        protected override ChangeProposalSearchHitViewModel ConvertToSearchHitViewModel(ChangeProposal document)
        {
            return new ChangeProposalSearchHitViewModel()
            {
                Id = document.Id,
                ChangeProposalNumber = document.DocumentNumber,
                Title = document.Title,
                Section = document.CurrentSection()!=null?document.CurrentSection().Name:"-"
            };
        }



        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<ChangeProposal> specificationBuilder)
        {
            //TODO Determine which are SL, ML or CO proposals

            if (ViewModel.ChangeProposalNumber != null)
            {
                specificationBuilder.AddAnd(cp=>cp.Number == ViewModel.ChangeProposalNumber);
                //TODO Determine group number.
            }
            if (ViewModel.ConfigurationItemId != null)
            {
                specificationBuilder.AddAnd(cp=>cp.ConfigurationItem.Id ==ViewModel.ConfigurationItemId);
            }
            if (ViewModel.IncorporatedIn != null)
            {
                specificationBuilder.AddAnd(cp => cp.EditionIncorporatedIn.Id == ViewModel.IncorporatedIn);
            }
            if (ViewModel.SectionId != null)
            {
                specificationBuilder.AddAnd(
                    cp=>cp.Movements.Where(m=>m.Archived==false).OrderByDescending(m=>m.MovedTime).
                        ThenByDescending(m=>m.Section.MovementOrder).FirstOrDefault().Section.Id == ViewModel.SectionId);
            }

        }
    }
}