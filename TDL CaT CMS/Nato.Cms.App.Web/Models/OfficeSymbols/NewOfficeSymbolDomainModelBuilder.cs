using System;
using System.Collections.Generic;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// Builder to create <see cref="OfficeSymbol"/> from <see cref="UpdateOfficeSymbolViewModel"/>.
    /// </summary>
    public class NewOfficeSymbolDomainModelBuilder
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model being populated from.
        /// </summary>
        private NewOfficeSymbolViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewOfficeSymbolDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public NewOfficeSymbolDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the view model to create the domain object from.
        /// </summary>
        /// <param name="viewModel">View model to use.</param>
        /// <returns>The current builder object.</returns>
        public NewOfficeSymbolDomainModelBuilder SetViewModel(NewOfficeSymbolViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds a new <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <returns>New symbol.</returns>
        public OfficeSymbol Build()
        {
            Validate();

            var officeSymbol = new OfficeSymbol(_viewModel.Name);

            var natoAgencies = new List<NatoAgency>();
            foreach (var agencyId in _viewModel.NatoOrganisations.SelectedValues)
            {
                natoAgencies.Add(_unitOfWork.GetRepository<NatoAgency>().Get(agencyId));
            }

            officeSymbol.NatoAgencies = natoAgencies;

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