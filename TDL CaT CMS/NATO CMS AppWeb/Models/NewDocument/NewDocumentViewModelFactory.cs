using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new document view model
    /// </summary>
    /// <typeparam name="T">Document View Model type</typeparam>
    public class NewDocumentViewModelFactory<T> : NewDocumentViewModelFactoryBase<T>
        where T : NewDocumentViewModel, new()
    {
        /// <summary>
        /// Factory that builds a new document view model
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        public NewDocumentViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser, Group sourceGroup)
            : base(unitOfWork, currentUser, sourceGroup)
        {
        }

        /// <summary>
        /// Builds a new document view model
        /// </summary>
        /// <returns>New view model</returns>
        public override T Build()
        {
            m_viewModelBeingBuilt = new T
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = GetReleasabilitiesSelectList(),
                OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice(),
                OriginatorsChoice = GetOriginatorsChoiceModal(),
                GroupId = _sourceGroup.Id
            };

            return m_viewModelBeingBuilt;
        }

        /// <summary>
        /// Gets releasbility members select modal
        /// </summary>
        /// <returns></returns>
        private ReleasabilityMembersViewModelModal GetOriginatorsChoiceModal()
        {
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                GetRepository<Community>(),
                GetRepository<Nation>());
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members =
                    releasabilityMembersHelper.PopulateCommunityNations(
                        new ReleasabilityMembersViewModel(),
                        GetRepository<Community>().GetNatoCommunity(),
                        m_currentUser.Nationality)
            };
            return originatorsChoiceViewModelModal;
        }

        /// <summary>
        /// Gets releasabilities select list
        /// </summary>
        /// <returns></returns>
        private SelectList GetReleasabilitiesSelectList()
        {
            var releasabilityHelper = new ReleasabilityHelper(m_currentUser, GetRepository<Releasability>());
            return releasabilityHelper.GetReleasabilitiesSelectList();
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by name.
        /// </summary>
        /// <returns>SelectList of classifications ordered by name.</returns>
        private SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(
                GetRepository<Classification>().Get()
                    .OrderBy(classification => classification.Name),
                "Id",
                "Name");
            return classificationsList;
        }

        /// <summary>
        /// Get a repository
        /// </summary>
        /// <typeparam name="TEntity">Entity type repository to be used with</typeparam>
        /// <returns>Generic repository</returns>
        private GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }
    }
}
