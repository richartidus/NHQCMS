using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Exceptions;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="ImsDocument"/> entities.
    /// </summary>
    public class ImsDocumentService : BaseDbEntityService<ImsDocument>, IImsDocumentService
    {
        /// <summary>
        /// Validator for validating the new document originator.
        /// </summary>
        private readonly DeleteUserDocumentOriginatorValidator _documentOriginatorValidator;

        /// <summary>
        /// Service for interaction with <see cref="Notification"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Service for interaction with <see cref="DocumentActionComment"/> entities.
        /// </summary>
        private readonly IDocumentActionCommentService _documentActionCommentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="notificationService">Service for interaction with <see cref="Notification"/> entities.</param>
        /// <param name="documentActionCommentService">Service for interaction with <see cref="DocumentActionComment"/> entities.</param>
        /// <param name="deleteUserDocumentOriginatorValidator">Validator for validating new document originators being assigned.</param>
        public ImsDocumentService(
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            IDocumentActionCommentService documentActionCommentService,
            DeleteUserDocumentOriginatorValidator deleteUserDocumentOriginatorValidator)
            : base(unitOfWork)
        {
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "cannot be null.");
            _documentActionCommentService = documentActionCommentService
                ?? throw new ArgumentNullException(nameof(documentActionCommentService), "Cannot be null");
            _documentOriginatorValidator = deleteUserDocumentOriginatorValidator
                ?? throw new ArgumentNullException(nameof(deleteUserDocumentOriginatorValidator), "Cannot be null");
        }

        /// <summary>
        /// Method for breaking the silence on an <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The document to break the silence on.</param>
        /// <param name="comment">The comment that was made during the silence break.</param>
        public void BreakSilence(ImsDocument imsDocument, DocumentActionComment comment)
        {
            imsDocument.SilenceBroken = true;
            Save(imsDocument);
            _documentActionCommentService.Save(comment);
        }

        /// <summary>
        /// Method for checking if an <see cref="ImsDocument"/> has passed it's Silence Procedure or For Comments Procedure.
        /// </summary>
        /// <param name="documents">The <see cref="ImsDocument"/> to notify the action officers for.</param>
        public void NotifyActionOfficers(IEnumerable<ImsDocument> documents)
        {
            if (documents == null)
            {
                throw new ArgumentNullException(nameof(documents), "Cannot be null.");
            }

            foreach (var document in documents)
            {
                // Select all the action officers.
                var actionOfficers = document
                    .ActionOfficers
                    .ToList();

                // Ensures the message is always in the correct context.
                var message = $"The {document.Group.Name} Document: {document.DocumentNumber} has passed its Comment Period / Silence Procedure end date. You can close it at any time.";
                if (document.EndOfCommentOrSilence > DateTime.UtcNow)
                {
                    message = $"The {document.Group.Name} Document: {document.DocumentNumber} is nearing the Comment Period / Silence Procedure end date. You can close it at any time.";
                }

                // Notify each action officer.
                foreach (var actionOfficer in actionOfficers)
                {
                    _notificationService
                        .SendNotification(
                        actionOfficer,
                        document.Group,
                        Notification.Categories.Information,
                        message,
                        "Documents",
                        "Document",
                        document.Id);
                }

                document.ActionOfficersNotified = true;
                Save(document);
            }
        }

        /// <summary>
        /// Method for closing a Comment Period / Silence Procedure.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to close the Comment Period / Silence Procedure for.</param>
        public void CloseCommentPeriodOrSilenceProcedure(ImsDocument imsDocument)
        {
            if (imsDocument.ActionType != ImsDocumentActionType.None)
            {
                imsDocument.EndOfCommentOrSilence = DateTime.UtcNow;
                imsDocument.ActionOfficersNotified = true;
                imsDocument.ActionType = ImsDocumentActionType.None;
                Save(imsDocument);
            }
            else
            {
                throw new InvalidDocumentStateException("Cannot close Comment Period / Silence Procedure because the document doesn't have one in progress.");
            }
        }

        /// <summary>
        /// Method to determine whether the current <see cref="User"/> is an action officer.
        /// </summary>
        /// <param name="document">The document to check.</param>
        /// <param name="currentUser">The current <see cref="User"/> to check.</param>
        /// <returns>True or false.</returns>
        public bool IsActionOfficer(ImsDocument document, User currentUser)
        {
            return document.ActionOfficers.Contains(currentUser);
        }

        /// <summary>
        /// Method for checking if any <see cref="ImsDocument"/>s have recently passed the end date of its silence procedure or end date.
        /// </summary>
        /// <remarks>
        /// Recurring hangfire job (ran minutely).
        /// </remarks>
        public void CommentPeriodOrSilenceProcedureCheck()
        {
            NotifyActionOfficers(GetDocumentsPassedEndDate());
        }

        /// <summary>
        /// Method for getting all the documents under a comment period or silence procedure.
        /// </summary>
        /// <returns>Documents under a comment period or silence procedure.</returns>
        public IQueryable<ImsDocument> GetAllUnderSilence()
        {
            return GetAll().Where(document =>
                document.ActionType != ImsDocumentActionType.None &&
                document.EndOfCommentOrSilence != null);
        }

        /// <summary>
        /// Method for notifying the action officers and originator with the message provided.
        /// </summary>
        /// <param name="document">The document to link to the notification and to get the action officers and originator from to notify.</param>
        /// <param name="message">The body of the notification.</param>
        /// <param name="currentUser">The current user.</param>
        public void NotifyActionOfficersAndOriginator(ImsDocument document, string message, User currentUser)
        {
            var usersToNotify = document
                .ActionOfficers
                .ToList();
            usersToNotify.Add(document.OriginatingUser);

            // In case the originator is also an action officer.
            usersToNotify.Distinct();

            if (usersToNotify.Contains(currentUser))
            {
                usersToNotify.Remove(currentUser);
            }

            foreach (var userToNotify in usersToNotify)
            {
                _notificationService.SendNotification(
                    userToNotify,
                    document.Group,
                    Notification.Categories.Action,
                    message,
                    "Documents",
                    "Document",
                    document.Id);
            }
        }

        /// <summary>
        /// Method for assigning a new document originator user.
        /// </summary>
        /// <param name="imsDocument">The document to assign a new originator user for.</param>
        /// <param name="user">The user to assign to the document as the new originator user.</param>
        public void AssignNewDocumentOriginatorUser(ImsDocument imsDocument, User user)
        {
            _documentOriginatorValidator.ValidateNewUserAssigned(imsDocument, user);
            imsDocument.AssignNewOriginatorUser(user);
            Save(imsDocument);
        }

        /// <summary>
        /// Gets all the <see cref="ImsDocument"/>s that have recently passed their end date.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{T}"/> of <see cref="ImsDocument"/>.</returns>
        private IEnumerable<ImsDocument> GetDocumentsPassedEndDate()
        {
            var lowTimeThreshold = DateTime.UtcNow.AddDays(-1);
            var highTimeThreshold = DateTime.UtcNow.AddHours(1);

            // Gets all the documents where the end date was passed recently (between yesterday and today)
            var documents = GetAll()
                .Where(doc => doc.EndOfCommentOrSilence != null
                && doc.ActionOfficersNotified == false
                && doc.EndOfCommentOrSilence.Value >= lowTimeThreshold
                && doc.EndOfCommentOrSilence.Value <= highTimeThreshold)
                .ToList();

            return documents;
        }
    }
}
