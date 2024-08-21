using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Domain.Services.UserService.UpdateUser.Implementation
{
    /// <summary>
    /// Service to handle user updates.
    /// </summary>
    public class UpdateUserService : IUpdateUserService
    {
        /// <summary>
        /// Notification service for sending out notifications to users within the system
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUserService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="notificationService">Service for interaction with <see cref="Notification"/> entities.</param>
        public UpdateUserService(
            UnitOfWork unitOfWork,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cnanot be null");
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null");
        }

        /// <inheritdoc/>
        public void TryUpdateUserAccounts(User user)
        {

        }
    }
}
