using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    public class NewOfficeSymbolViewModelBuilder
    {
        private readonly UnitOfWork _unitOfWork;

        private NewOfficeSymbolViewModel _viewModel;

        public NewOfficeSymbolViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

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

        private void PopulateNatoAgencies()
        {
            var natoAgencies = _unitOfWork.GetRepository<NatoAgency>()
                .Get()
                .OrderBy(natoAgency => natoAgency.Name);

            _viewModel.NatoAgencies = CheckableListTableHelpers.EntitiesToCheckableList(
                natoAgencies,
                natoAgency => natoAgency.Name);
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