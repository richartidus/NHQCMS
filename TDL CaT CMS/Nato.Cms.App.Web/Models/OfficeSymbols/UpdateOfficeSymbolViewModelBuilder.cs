using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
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
        /// Initializes a new instance of the <see cref="UpdateOfficeSymbolViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public UpdateOfficeSymbolViewModelBuilder(UnitOfWork unitOfWork)
        {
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
        /// Populates properties on the provided <see cref="UpdateOfficeSymbolViewModel"/>.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public UpdateOfficeSymbolViewModel Build()
        {
            Validate();

            var viewModel = new UpdateOfficeSymbolViewModel
            {
                Id = _domainModel.Id,
                Name = _domainModel.Name,
                NatoAgencies = PopulateNatoAgencies()
            };

            return viewModel;
        }

        /// <summary>
        /// Gets the values for the <see cref="UpdateOfficeSymbolViewModel.NatoAgencies"/> property.
        /// </summary>
        /// <returns>Values for the property.</returns>
        private IEnumerable<CheckableListTableViewModel> PopulateNatoAgencies()
        {
            var allNatoAgencies = _unitOfWork.GetRepository<NatoAgency>()
                .Get()
                .OrderBy(natoAgency => natoAgency.Name);

            var checkableListTable = CheckableListTableHelpers.EntitiesToCheckableList(
                allNatoAgencies,
                natoAgency => natoAgency.Name);

            foreach (var natoAgencyOption in checkableListTable)
            {
                if (_domainModel.NatoAgencies.Any(natoAgency => natoAgency.Id == natoAgencyOption.Id))
                {
                    natoAgencyOption.Checked = true;
                }
            }

            return checkableListTable;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_domainModel == null)
            {
                throw new BuilderException($"{nameof(SetDomainModel)} not called or set to null.", nameof(SetDomainModel));
            }
        }
    }
}