using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// Builder to update <see cref="OfficeSymbol"/> from <see cref="UpdateOfficeSymbolViewModel"/>.
    /// </summary>
    public class UpdateOfficeSymbolDomainModelBuilder
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model being populated from.
        /// </summary>
        private UpdateOfficeSymbolViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficeSymbolDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public UpdateOfficeSymbolDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the view model to update the domain object from.
        /// </summary>
        /// <param name="viewModel">View model to use.</param>
        /// <returns>The current builder object.</returns>
        public UpdateOfficeSymbolDomainModelBuilder SetViewModel(UpdateOfficeSymbolViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds an updated <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <returns>Populated symbol.</returns>
        public OfficeSymbol Build()
        {
            Validate();

            var officeSymbol = _unitOfWork.GetRepository<OfficeSymbol>().Get(_viewModel.Id);
            officeSymbol.Name = _viewModel.Name;

            // Replace all existing agencies.
            officeSymbol.NatoAgencies.Clear();
            foreach (var agencyId in _viewModel.NatoOrganisations.SelectedValues)
            {
                officeSymbol.NatoAgencies.Add(_unitOfWork.GetRepository<NatoAgency>().Get(agencyId));
            }

            return officeSymbol;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException($"{nameof(SetViewModel)} not called or set to null.", nameof(SetViewModel));
            }
        }
    }
}