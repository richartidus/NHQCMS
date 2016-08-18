using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Builders
{
    /// <summary>
    /// Builder for constructing a <see cref="NationViewModel"/>.
    /// </summary>
    public class NationViewModelBuilder
    {
        /// <summary>
        /// Unit of work for access to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The nation that will construct the view model.
        /// </summary>
        private Nation _nation;

        /// <summary>
        /// Initializes a new instance of the <see cref="NationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        public NationViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"The unit of work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Set the <see cref="Nation"/> model.
        /// </summary>
        /// <param name="nation">The model to set.</param>
        /// <returns>The builder, with the <see cref="Nation"/> model set.</returns>
        public NationViewModelBuilder SetDomainModel(Nation nation)
        {
            _nation = nation;

            return this;
        }

        /// <summary>
        /// Construct a new <see cref="NationViewModel"/> from the values provided.
        /// </summary>
        /// <returns>View model constructed from the values provided.</returns>
        public NationViewModel Build()
        {
            Validate();
            return new NationViewModel
            {
                Id = _nation.Id,
                Abbreviation = _nation.Abbreviation,
                Name = _nation.Name,
                ShortAbbreviation = _nation.Abbreviation,
                Communities = GetCommunitiesList(),
                CommunityNames = _nation.Communities.Select(community => community.Name)
            };
        }

        /// <summary>
        /// Retrieve the list of communities for a view model.
        /// </summary>
        /// <returns>List of communities for a view model, derived from a domain model.</returns>
        private IEnumerable<CheckableListTableViewModel> GetCommunitiesList()
        {
            var communities = _unitOfWork.GetRepository<Community>().Get();
            var checkedListTable = CheckableListTableHelpers.EntitiesToCheckableList(communities, community => community.Name);
            foreach (var checkedListItem in checkedListTable)
            {
                if (_nation.Communities.Any(community => community.Id == checkedListItem.Id))
                {
                    checkedListItem.Checked = true;
                }
            }

            return checkedListTable;
        }

        /// <summary>
        /// Validate the setup before building.
        /// </summary>
        private void Validate()
        {
            if (_nation == null)
            {
                throw new BuilderException("The Nation was null", nameof(_nation));
            }
        }
    }
}