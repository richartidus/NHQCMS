using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NatoAgencies
{
    /// <summary>
    /// Builder for constructing <see cref="NatoAgency"/> entities from <see cref="NatoAgencyItemViewModel"/> entities.
    /// </summary>
    public class NatoAgencyDomainModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to construct domain model from.
        /// </summary>
        private NatoAgencyItemViewModel _viewModel;

        /// <summary>
        /// Domain model to update.
        /// </summary>
        private NatoAgency _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoAgencyDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Set the view model to construct the domain model with.
        /// </summary>
        /// <param name="viewModel">View model  to construct the domain model with.</param>
        /// <returns>Current builder instance.</returns>
        public NatoAgencyDomainModelBuilder WithViewModel(NatoAgencyItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Sets the existing domain model to construct the domain model with.
        /// </summary>
        /// <param name="domainModel">Existing domain model to construct the domain model with.</param>
        /// <returns>Current builder instance.</returns>
        public NatoAgencyDomainModelBuilder WithDomainModel(NatoAgency domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Construct a new <see cref="NatoAgency"/> from the values provided.
        /// </summary>
        /// <returns>View model constructed from the values provided.</returns>
        public NatoAgency Build()
        {
            Validate();
            var natoBody = _unitOfWork.GetRepository<NatoBody>().Get(_viewModel.SeniorBodyId);
            var natoAgency = _domainModel ?? new NatoAgency(_viewModel.Name, natoBody);

            natoAgency.Name = _viewModel.Name;
            natoAgency.SeniorNatoBody = natoBody;

            return natoAgency;
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown when the builder is not in a state to build.</exception>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException("View Model cannot be null", nameof(_viewModel));
            }
        }
    }
}