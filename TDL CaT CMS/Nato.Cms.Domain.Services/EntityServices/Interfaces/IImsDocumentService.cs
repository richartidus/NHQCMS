using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface service for interaction with <see cref="ImsDocument"/> entities.
    /// </summary>
    public interface IImsDocumentService : IBaseDbEntityService<ImsDocument>
    {
        /// <summary>
        /// Method for breaking the silence on an <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The document to break the silence on.</param>
        /// <param name="comment">The comment that was made during the silence break.</param>
        void BreakSilence(ImsDocument imsDocument, DocumentActionComment comment);

        /// <summary>
        /// Method for checking if any <see cref="ImsDocument"/>s have recently passed the end date of its silence procedure or end date.
        /// </summary>
        void CommentPeriodOrSilenceProcedureCheck();

        /// <summary>
        /// Method for checking if an <see cref="ImsDocument"/> has passed it's Silence Procedure or For Comments Procedure.
        /// </summary>
        /// <param name="documents">The <see cref="ImsDocument"/> to notify the action officers for.</param>
        void NotifyActionOfficers(IEnumerable<ImsDocument> documents);

        /// <summary>
        /// Method to determine whether the current <see cref="User"/> is an action officer.
        /// </summary>
        /// <param name="document">The document to check.</param>
        /// <param name="currentUser">The current <see cref="User"/> to check.</param>
        /// <returns>True or false.</returns>
        bool IsActionOfficer(ImsDocument document, User currentUser);

        /// <summary>
        /// Method for closing a Comment Period / Silence Procedure.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to close the Comment Period / Silence Procedure for.</param>
        void CloseCommentPeriodOrSilenceProcedure(ImsDocument imsDocument);

        /// <summary>
        /// Method for getting all the documents under a comment period or silence procedure.
        /// </summary>
        /// <returns>Documents under a comment period or silence procedure.</returns>
        IQueryable<ImsDocument> GetAllUnderSilence();

        /// <summary>
        /// Method for notifying the action officers and originator with the message provided.
        /// </summary>
        /// <param name="document">The document to link to the notification and to get the action officers and originator from to notify.</param>
        /// <param name="message">The body of the notification.</param>
        /// <param name="currentUser">The current user.</param>
        void NotifyActionOfficersAndOriginator(ImsDocument document, string message, User currentUser);

        /// <summary>
        /// Method for assigning a new document originator user.
        /// </summary>
        /// <param name="imsDocument">The document to assign a new originator user for.</param>
        /// <param name="user">The user to assign to the document as the new originator user.</param>
        void AssignNewDocumentOriginatorUser(ImsDocument imsDocument, User user);
    }
}
