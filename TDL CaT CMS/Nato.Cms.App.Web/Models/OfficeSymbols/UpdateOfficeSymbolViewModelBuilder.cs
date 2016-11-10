using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// Populates an <see cref="UpdateOfficeSymbolViewModel"/>.
    /// </summary>
    public class UpdateOfficeSymbolViewModelBuilder
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Domain model being updated.
        /// </summary>
        private OfficeSymbol _domainModel;

        /// <summary>
        /// View model to use.
        /// </summary>
        private UpdateOfficeSymbolViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficeSymbolViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public UpdateOfficeSymbolViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the domain model to update.
        /// </summary>
        /// <param name="domainModel">Domain model to populate.</param>
        /// <returns>The current builder object.</returns>
        public UpdateOfficeSymbolViewModelBuilder SetDomainModel(OfficeSymbol domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Sets the view model to use instead.
        /// </summary>
        /// <param name="viewModel">View model to use.</param>
        /// <returns>The current builder object.</returns>
        public UpdateOfficeSymbolViewModelBuilder SetViewModel(UpdateOfficeSymbolViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Populates properties on the provided <see cref="UpdateOfficeSymbolViewModel"/>.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public UpdateOfficeSymbolViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                _viewModel = new UpdateOfficeSymbolViewModel
                {
                    Id = _domainModel.Id,
                    Name = _domainModel.Name,
                    NatoAgencies =
                    {
                        SelectedValuesString = string.Join(";", _domainModel.NatoAgencies.Select(user => user.Id))
                    }
                };
            }

            _viewModel.NatoAgencies.AvailableChoices = PopulateNatoAgenciesSelectList();

            return _viewModel;
        }

        /// <summary>
        /// Gets the values for the <see cref="UpdateOfficeSymbolViewModel.NatoAgencies"/> property.
        /// </summary>
        /// <returns>Values for the property.</returns>
        private SelectList PopulateNatoAgenciesSelectList()
        {
            var natoAgencies = _unitOfWork.GetRepository<NatoAgency>()
                .Get()
                .OrderBy(natoAgency => natoAgency.Name);

            return new SelectList(natoAgencies, "Id", "Name");
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null && _domainModel == null)
            {
                throw new BuilderException($"{nameof(SetViewModel)} or {nameof(SetDomainModel)} not called or set to null.", $"{nameof(SetViewModel)}/{nameof(SetDomainModel)}");
            }
        }
    }
}