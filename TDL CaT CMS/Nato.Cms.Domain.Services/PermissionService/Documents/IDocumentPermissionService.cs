using System;
using System.Linq.Expressions;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    public interface IDocumentPermissionService
    {
        /// <summary>
        /// Checks if the user the service is for has the passed permission on a document.
        /// </summary>
        /// <param name="document">The document to check the permission for.</param>
        /// <param name="permissionToCheck">The document property containing the required permission.</param>
        /// <returns>True if the user has the permission, false otherwise.</returns>
        bool HasDocumentPermissionFromProperty(
            IDocument document,
            Expression<Func<IDocument, Permission>> permissionToCheck);

        /// <summary>
        /// Checks if the user the service is for has the passed permission on a document.
        /// </summary>
        /// <param name="document">The document to check the permission for.</param>
        /// <param name="requiredPermission">The permission the user required on the document.</param>
        /// <returns>True if the user has the permission, false otherwise.</returns>
        bool HasDocumentPermission(IDocument document, Permission requiredPermission);

        /// <summary>
        /// Checks that the current user has the correct document permission from a document property. Throws if they do not.
        /// </summary>
        /// <param name="document">The document the user is attempting to view.</param>
        /// <param name="permissionToCheck">The document property containing the required permission.</param>
        void RequiresDocumentPermissionFromProperty(
            IDocument document,
            Expression<Func<IDocument, Permission>> permissionToCheck);

        /// <summary>
        /// Checks that the current user has the correct document permission. Throws if they do not.
        /// </summary>
        /// <param name="document">The document the user is attempting to view.</param>
        /// <param name="requiredPermission">The permission the current user must have for the document.</param>
        void RequiresDocumentPermission(IDocument document, Permission requiredPermission);

        /// <summary>
        /// Checks if a user has the correct permissions and/or participating entity to view a documents metadata.
        /// Throws if the user does not have permission.
        /// </summary>
        /// <param name="documentBeingViewed">The document that the user is attempting to view.</param>
        /// <exception cref="MissingPermissionException">
        /// Thrown if the user does not have permission to view the document metadata.
        /// This could be due to the user having an incorrect role, missing permissions or not being part of the participating
        /// entity the document is for.
        /// </exception>
        void RequireViewDocumentPermission(IDocument documentBeingViewed);

        /// <summary>
        /// Checks if the user has the correct participating entity and permission to view draft documents.
        /// </summary>
        /// <param name="documentWithDraft">The document containing the draft being viewed.</param>
        /// <returns>True if user the service is for can view drafts, false otherwise.</returns>
        bool CanViewDraft(IDocument documentWithDraft);

        /// <summary>
        /// Checks if the user has permission to edit a draft document.
        /// </summary>
        /// <param name="documentWithDraft">The document containing the draft.</param>
        /// <returns>True if the user has permission to edit draft documents, false otherwise.</returns>
        bool CanEditDraft(IDocument documentWithDraft);

        /// <summary>
        /// Checks if the user has permission to delete a draft document.
        /// </summary>
        /// <param name="documentWithDraft">The document containing the draft.</param>
        /// <returns>True if the user has permission to delete draft documents, false otherwise.</returns>
        bool CanDeleteDraft(IDocument documentWithDraft);

        /// <summary>
        /// Validates whether the current user can edit metadata for a document.
        /// </summary>
        /// <param name="document">Document to validate whether the current user has permission to edit metadata for.</param>
        /// <returns>Boolean value as to whether the current user can edit metadata.</returns>
        /// <remarks>
        /// Rules are:
        /// 1) User must have the permission assigned to him to Create/Edit Draft documents.
        /// 2) User must be of the same Originator Participating entity.
        /// 3) Document must have a revision that is in draft.
        /// 4) Revision must be checked in.
        /// </remarks>
        bool CanEditMetadata(IDocument document);
    }
}
