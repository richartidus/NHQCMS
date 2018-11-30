using System;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NatoAgencies
{
    /// <summary>
    /// Builder for a <see cref="NatoAgencyItemViewModel"/> object.
    /// </summary>
    public class NatoAgencyViewModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to update and construct new view model with.
        /// </summary>
        private NatoAgencyItemViewModel _viewModel;

        /// <summary>
        /// Existing domain model to construct the new view model with.
        /// </summary>
        private NatoAgency _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoAgencyViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Set the existing view model for the new view model.
        /// </summary>
        /// <param name="viewModel">Existing view model for the new view model to construct with.</param>
        /// <returns>Existing view model builder.</returns>
        public NatoAgencyViewModelBuilder WithViewModel(NatoAgencyItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Sets the domain model to construct the new view model with.
        /// </summary>
        /// <param name="domainModel">Existing domain model for the new view model to construct with.</param>
        /// <returns>Existing view model builder.</returns>
        public NatoAgencyViewModelBuilder WithDomainModel(NatoAgency domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Build the view model using the provided configuration.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public NatoAgencyItemViewModel Build()
        {
            var viewModel = _viewModel ?? new NatoAgencyItemViewModel();
            if (_domainModel != null)
            {
                viewModel.Id = _domainModel.Id;
                viewModel.Name = _domainModel.Name;
                viewModel.SeniorBodyId = _domainModel.SeniorNatoBody.Id;
                viewModel.SeniorBodyName = _domainModel.SeniorNatoBody.Name;
            }

            viewModel.NatoBodies = GetNatoBodies();

            return viewModel;
        }

        /// <summary>
        /// Construct and return the <see cref="NatoBody"/> entities available for selection.
        /// </summary>
        /// <returns>Select list with <see cref="NatoBody"/> entities available for selection.</returns>
        private SelectList GetNatoBodies()
        {
            var natoBodies = _unitOfWork.GetRepository<NatoBody>().Get();
            return new SelectList(natoBodies, "Id", "Name");
        }
    }
}