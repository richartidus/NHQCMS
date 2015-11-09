using System;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that will build a view model for the generate AC/322 document view.
    /// </summary>
    public class NewAc322DocumentViewModelFactory:NewDocumentViewModelFactoryBase<NewAc322DocumentViewModel>
    {
        /// <summary>
        /// Factory that will build a view model for the generate AC/322 document view.
        /// </summary>
        /// <param name="unitOfWork">Unit of work factory will use</param>
        /// <param name="currentUser">The user attempting to veiw the generate document page</param>
        public NewAc322DocumentViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser) : base(unitOfWork, currentUser)
        {
        }

        /// <summary>
        /// Build view model for the generate AC/322 view
        /// </summary>
        /// <returns></returns>
        public override NewAc322DocumentViewModel Build()
        {
            var documentViewFactory = new NewDocumentViewModelFactory<NewAc322DocumentViewModel>(m_unitOfWork,
                m_currentUser);

            var viewModel = documentViewFactory.Build();

            var currentYear = DateTime.UtcNow.Year;
            var validYears = new int[3] { currentYear, currentYear - 1, currentYear - 2 };
            viewModel.ValidYears = new SelectList(validYears, currentYear);

            var communities =
                GetRepository<Community>()
                    .Get(community => community.IsNatoCommunity || community.Abbreviation == "EAPC");

            viewModel.Communities = new SelectList(communities, "Id", "Abbreviation");

            var targetSubstructures =
                GetRepository<Group>()
                    .Get(group => group.GroupType == GroupType.Board || group.GroupType == GroupType.CAP);

            viewModel.TargetSubstructures = new SelectList(targetSubstructures, "Id", "Name");

            return viewModel;
        }
    }
}