using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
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
        /// <see cref="OfficeSymbol"/> being updated.
        /// </summary>
        private OfficeSymbol _officeSymbol;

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

            _officeSymbol = _unitOfWork.GetRepository<OfficeSymbol>().Get(_viewModel.Id);
            _officeSymbol.Name = _viewModel.Name;

            // Replace all existing organisations.
            _officeSymbol.NatoAgencies.Clear();
            _officeSymbol.NatoBodies.Clear();
            _officeSymbol.IncludesNhqc3s = false;

            PopulateAssociatedOrganisations();

            return _officeSymbol;
        }

        /// <summary>
        /// Populates <see cref="OfficeSymbol.IncludesNhqc3s"/>, <see cref="OfficeSymbol.NatoBodies"/> and
        /// <see cref="OfficeSymbol.NatoAgencies"/>.
        /// </summary>
        private void PopulateAssociatedOrganisations()
        {
            var selectedOrganisationIds = _viewModel.NatoOrganisations.SelectedValues.ToList();

            if (selectedOrganisationIds.Contains((int)NatoOrganisations.NHQC3S))
            {
                // NHQC3S has been selected. Add it to the symbol and then remove it from the list of IDs,
                // since it doesn't exist in the database and will cause issues when querying.
                _officeSymbol.IncludesNhqc3s = true;
                selectedOrganisationIds.Remove((int)NatoOrganisations.NHQC3S);
            }

            foreach (var selectedOrganisationId in selectedOrganisationIds)
            {
                var natoOrganisation = _unitOfWork.GetRepository<NatoWorkingStructure>().Get(selectedOrganisationId);

                if (natoOrganisation is NatoBody)
                {
                    _officeSymbol.NatoBodies.Add(natoOrganisation as NatoBody);
                }
                else if (natoOrganisation is NatoAgency)
                {
                    _officeSymbol.NatoAgencies.Add(natoOrganisation as NatoAgency);
                }
                else
                {
                    throw new NonNatoOrganisationException(natoOrganisation);
                }
            }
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