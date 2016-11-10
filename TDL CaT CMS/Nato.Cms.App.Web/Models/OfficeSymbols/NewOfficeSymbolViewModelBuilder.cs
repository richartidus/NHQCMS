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
    /// Populates an <see cref="NewOfficeSymbolViewModel"/>.
    /// </summary>
    public class NewOfficeSymbolViewModelBuilder
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model being populated.
        /// </summary>
        private NewOfficeSymbolViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewOfficeSymbolViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public NewOfficeSymbolViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel">View model to populate.</param>
        /// <returns>The current builder object.</returns>
        public NewOfficeSymbolViewModelBuilder SetViewModel(NewOfficeSymbolViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Populates properties on the provided <see cref="NewOfficeSymbolViewModel"/>.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public NewOfficeSymbolViewModel Build()
        {
            Validate();

            PopulateNatoAgencies();

            return _viewModel;
        }

        /// <summary>
        /// Populates the <see cref="NewOfficeSymbolViewModel.NatoAgencies"/> property.
        /// </summary>
        private void PopulateNatoAgencies()
        {
            var natoAgencies = _unitOfWork.GetRepository<NatoAgency>()
                .Get()
                .OrderBy(natoAgency => natoAgency.Name);

            _viewModel.NatoAgencies.AvailableChoices = new SelectList(natoAgencies, "Id", "Name");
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