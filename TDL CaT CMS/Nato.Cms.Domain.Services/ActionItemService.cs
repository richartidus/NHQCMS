using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services
{
    /// <summary>
    /// Service for working with <see cref="ActionItem"/>.
    /// </summary>
    public class ActionItemService
    {
        /// <summary>
        /// Repository for access to <see cref="ActionItem"/> entities.
        /// </summary>
        private readonly GenericRepository<ActionItem> _actionItemRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public ActionItemService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _actionItemRepository = unitOfWork.GetRepository<ActionItem>();
        }

        /// <summary>
        /// Saves an <see cref="ActionItem"/> to the repository.
        /// </summary>
        /// <param name="actionItem">The item to save.</param>
        public void Save(ActionItem actionItem)
        {
            if (actionItem == null)
            {
                throw new ArgumentNullException(nameof(actionItem));
            }

            _actionItemRepository.Save(actionItem);
        }
    }
}
