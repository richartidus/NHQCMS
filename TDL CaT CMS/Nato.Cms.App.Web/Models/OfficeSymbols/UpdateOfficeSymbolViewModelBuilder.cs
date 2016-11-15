using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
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
                    NatoOrganisations =
                    {
                        SelectedValuesString = GetNatoOrganisationsSelectedValuesString()
                    }
                };
            }

            PopulateNatoOrganisations();

            return _viewModel;
        }

        /// <summary>
        /// Converts a <see cref="NatoWorkingStructure"/> to a <see cref="SelectListItem"/>.
        /// </summary>
        /// <param name="workingStructure">Structure to convert from.</param>
        /// <returns><see cref="SelectListItem"/> representation of provided structure.</returns>
        private static SelectListItem ConvertWorkingStructureToSelectListItem(NatoWorkingStructure workingStructure)
        {
            return new SelectListItem { Value = workingStructure.Id.ToString(), Text = workingStructure.Name };
        }

        /// <summary>
        /// Gets the string to use when populating <see cref="UpdateOfficeSymbolViewModel.NatoOrganisations"/>.
        /// </summary>
        /// <returns>String populated with IDs.</returns>
        private string GetNatoOrganisationsSelectedValuesString()
        {
            var allIds = new List<int>();

            allIds.AddRange(_domainModel.NatoBodies.Select(natoBody => natoBody.Id));
            allIds.AddRange(_domainModel.NatoAgencies.Select(natoAgency => natoAgency.Id));
            if (_domainModel.IncludesNhqc3s)
            {
                allIds.Add((int)NatoOrganisations.NHQC3S);
            }

            return string.Join(";", allIds);
        }

        /// <summary>
        /// Populates the <see cref="NewOfficeSymbolViewModel.NatoOrganisations"/> property.
        /// </summary>
        private void PopulateNatoOrganisations()
        {
            var natoOrganisations = new List<SelectListItem>();

            // Add agencies to the list.
            natoOrganisations.AddRange(_unitOfWork
                .GetRepository<NatoAgency>()
                .Get()
                .Select(ConvertWorkingStructureToSelectListItem));

            // Add bodies to the list.
            natoOrganisations.AddRange(_unitOfWork
                .GetRepository<NatoBody>()
                .Get()
                .Select(ConvertWorkingStructureToSelectListItem));

            // Add NHQC3S to the list.
            natoOrganisations.Add(new SelectListItem
            {
                Value = ((int)NatoOrganisations.NHQC3S).ToString(),
                Text = NatoOrganisations.NHQC3S.ToString()
            });

            // Add list to view model after sorting.
            _viewModel.NatoOrganisations.AvailableChoices = new SelectList(
                natoOrganisations.OrderBy(natoOrganisation => natoOrganisation.Text),
                    nameof(SelectListItem.Value),
                    nameof(SelectListItem.Text));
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