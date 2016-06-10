using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    public class NewOfficeSymbolDomainModelBuilder
    {
        private readonly UnitOfWork _unitOfWork;

        private NewOfficeSymbolViewModel _viewModel;

        public NewOfficeSymbolDomainModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public NewOfficeSymbolDomainModelBuilder SetViewModel(NewOfficeSymbolViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        public OfficeSymbol Build()
        {
            Validate();

            var officeSymbol = new OfficeSymbol(_viewModel.Name);

            var natoAgencies = new List<NatoAgency>();
            foreach (var agencyId in _viewModel.NatoAgencies.Where(a => a.Checked).Select(a => a.Id))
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