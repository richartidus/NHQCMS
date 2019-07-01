using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// A base document permission service for the passed user.
    /// </summary>
    public abstract class BaseDocumentPermissionService : IDocumentPermissionService
    {
        /// <summary>
        /// Permission Checker to use for account permission checks.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDocumentPermissionService"/> class.
        /// </summary>
        /// <param name="permissionChecker">The permission checker service to use for checking permissions.</param>
        /// <param name="revisionService">Revision service for interaction with <see cref="Revision"/> entities.</param>
        /// <param name="user">The user the document permission service is for.</param>
        protected BaseDocumentPermissionService(IPermissionChecker permissionChecker, IDocumentRevisionService revisionService, User user)
        {
            _permissionChecker = permissionChecker;
            RevisionService = revisionService;
            User = user;
        }

        /// <summary>
        /// Gets the service for interaction with <see cref="Revision"/> entities.
        /// </summary>
        protected IDocumentRevisionService RevisionService { get; private set; }

        /// <summary>
        /// Gets the user the permission checks are for.
        /// </summary>
        protected User User { get; private set; }

        /// <summary>
        /// Checks if the user the service is for has the passed permission on a document.
        /// </summary>
        /// <param name="document">The document to check the permission for.</param>
        /// <param name="permissionToCheck">The document property containing the required permission.</param>
        /// <returns>True if the user has the permission, false otherwise.</returns>
        public bool HasDocumentPermissionFromProperty(
            IDocument document,
            Expression<Func<IDocument, Permission>> permissionToCheck)
        {
            var requiredPermission = permissionToCheck.Compile()(document);
            return HasDocumentPermission(document, requiredPermission);
        }

        /// <summary>
        /// Checks if the user the service is for has the passed permission on a document.
        /// </summary>
        /// <param name="document">The document to check the permission for.</param>
        /// <param name="requiredPermission">The permission the user required on the document.</param>
        /// <returns>True if the user has the permission, false otherwise.</returns>
        public bool HasDocumentPermission(IDocument document, Permission requiredPermission)
        {
            return _permissionChecker.HasPermission(
                GetUserGroupAccountForDocument(document),
                requiredPermission);
        }

        /// <summary>
        /// Checks that the current user has the correct document permission from a document property. Throws if they do not.
        /// </summary>
        /// <param name="document">The document the user is attempting to view.</param>
        /// <param name="permissionToCheck">The document property containing the required permission.</param>
        public void RequiresDocumentPermissionFromProperty(
            IDocument document,
            Expression<Func<IDocument, Permission>> permissionToCheck)
        {
            var requiredPermission = permissionToCheck.Compile()(document);
            if (!HasDocumentPermission(document, requiredPermission))
            {
                throw new MissingPermissionException(
                    string.Format(
                        "User ID '{0}' does not have the permission '{1}' for document '{2}' ({3}).",
                        User.Id,
                        EnumHelper.GetValueDisplayName<Permission>(requiredPermission),
                        document.Id,
                        document.Type.Name));
            }
        }

        /// <summary>
        /// Checks that the current user has the correct document permission. Throws if they do not.
        /// </summary>
        /// <param name="document">The document the user is attempting to view.</param>
        /// <param name="requiredPermission">The permission the current user must have for the document.</param>
        public void RequiresDocumentPermission(IDocument document, Permission requiredPermission)
        {
            if (!HasDocumentPermission(document, requiredPermission))
            {
                throw new MissingPermissionException(
                    string.Format(
                        "User ID '{0}' does not have the permission '{1}' for document '{2}' ({3}).",
                        User.Id,
                        EnumHelper.GetValueDisplayName<Permission>(requiredPermission),
                        document.Id,
                        document.Type.Name));
            }
        }

        /// <summary>
        /// Same as the <see cref="CanViewDocumentMetadata"/> method, but throws if the user does not have permission. />
        /// </summary>
        /// <param name="documentBeingViewed">The document that the user is attempting to view.</param>
        /// <exception cref="MissingPermissionException">
        /// Thrown if the user does not have permission to view the document metadata.
        /// This could be due to the user having an incorrect role, missing permissions or not being part of the participating
        /// entity the document is for.
        /// </exception>
        public void RequireViewDocumentPermission(IDocument documentBeingViewed)
        {
            if (!CanViewDocumentMetadata(documentBeingViewed))
            {
                throw new MissingPermissionException(
                    string.Format(
                        "User ID '{0}' does not have the correct permission or participating entity to view metadata for document '{1}' ({2}).",
                        User.Id,
                        documentBeingViewed.Id,
                        documentBeingViewed.Type.Name));
            }
        }

        /// <summary>
        /// Checks if the user has the correct participating entity and permission to view draft documents.
        /// </summary>
        /// <param name="documentWithDraft">The document containing the draft being viewed.</param>
        /// <returns>True if user the service is for can view drafts, false otherwise.</returns>
        public bool CanViewDraft(IDocument documentWithDraft)
        {
            var userCanViewDraft = false;

            try
            {
                userCanViewDraft = CanViewDraftOfDocument(documentWithDraft);
            }
            catch (GroupAccountNotFoundException)
            {
                // User doesn't have group account, so permission check failed on group permissions
            }

            if (UserIsDraftCollaborator(documentWithDraft))
            {
                userCanViewDraft = true;
            }
            else if (CanManageMissingFilesOfDocument(documentWithDraft))
            {
                userCanViewDraft = true;
            }

            return userCanViewDraft;
        }

        /// <summary>
        /// Checks if the user can manage missing files within the documents <see cref="Group"/>.
        /// </summary>
        /// <param name="document">Document to check if user can manage missing files on.</param>
        /// <returns>True if user can manage missing files associated with the document.</returns>
        private bool CanManageMissingFilesOfDocument(IDocument document)
        {
            var userGroupAccount = GetUserGroupAccountForDocument(document);
            return _permissionChecker.HasPermission(userGroupAccount, Permission.GroupsManageMissingFiles);
        }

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
        public virtual bool CanEditMetadata(IDocument document)
        {
            var canEditMetadata = false;

            try
            {
                var rulesToValidate = new List<bool>()
                {
                    HasDocumentPermission(document, Permission.DocumentsCreateDraftDocuments),
                    GetDocumentOwner(document).Id == document.Originator.Id,
                    document.HasDraft && RevisionService.DraftExists(document.Draft),
                    document.HasDraft && RevisionService.DraftCheckedOut(document.Draft) == false,
                    CanEditDraft(document)
                };

                canEditMetadata = rulesToValidate.TrueForAll(rule => rule);
            }
            catch (GroupAccountNotFoundException)
            {
                canEditMetadata = false;
            }

            return canEditMetadata;
        }

        /// <summary>
        /// Checks if the user has permission to edit a draft document.
        /// </summary>
        /// <param name="documentWithDraft">The document containing the draft.</param>
        /// <returns>True if the user has permission to edit draft documents, false otherwise.</returns>
        public bool CanEditDraft(IDocument documentWithDraft)
        {
            var userCanEditDraft = false;

            try
            {
                userCanEditDraft = CanEditDraftOfDocument(documentWithDraft);
            }
            catch (GroupAccountNotFoundException)
            {
                // User doesn't have group account, so permission check failed on group permissions
            }

            if (UserIsDraftCollaborator(documentWithDraft))
            {
                userCanEditDraft = GetActiveCollaboratorsForDocument(documentWithDraft).Any(
                    collaborator =>
                        collaborator.User.Id == User.Id
                        && collaborator.CollaborationRight == CollaborationRight.ReadWrite);
            }

            return userCanEditDraft;
        }

        /// <summary>
        /// Returns a boolean value as to whether the current user can delete a draft document.
        /// </summary>
        /// <param name="documentWithDraft">The document containing the draft.</param>
        /// <returns>True if the user can delete the draft document.</returns>
        public bool CanDeleteDraft(IDocument documentWithDraft)
        {
            return CanEditDraft(documentWithDraft);
        }

        /// <summary>
        /// Gets the users account for the document.
        /// </summary>
        /// <param name="document">The document to get the group account of.</param>
        /// <returns>Group account for the user this service is for and for the group the document is for.</returns>
        protected abstract Account GetUserGroupAccountForDocument(IDocument document);

        /// <summary>
        /// Child classes are expected to implement the check on whether a user can edit a document
        /// </summary>
        /// <param name="documentWithDraft">Document permission check is required on</param>
        /// <returns>Result of query</returns>
        protected abstract bool CanViewDraftOfDocument(IDocument documentWithDraft);

        /// <summary>
        /// Hands responsability of checking if document can be edited to the child
        /// </summary>
        /// <param name="documentWithDraft">Document to check</param>
        /// <returns>Result of query</returns>
        protected abstract bool CanEditDraftOfDocument(IDocument documentWithDraft);

        /// <summary>
        /// Return the <see cref="DocumentOwner"/> for the <see cref="Document"/> being
        /// checked for permissions.
        /// </summary>
        /// <param name="document">The <see cref="Document"/> being checked for permissions.</param>
        /// <returns>The <see cref="DocumentOwner"/> for the <see cref="Document"/>.</returns>
        protected abstract DocumentOwner GetDocumentOwner(IDocument document);

        /// <summary>
        /// Checks if a user has the correct permissions and/or participating entity to view a documents metadata.
        /// </summary>
        /// <param name="documentBeingViewed">The document that is attempting to be viewed by the user.</param>
        /// <returns>True if the user the service is for can view document metadata, false otherwise.</returns>
        public virtual bool CanViewDocumentMetadata(IDocument documentBeingViewed)
        {
            var canViewDocumentData = false;

            if (documentBeingViewed.OnlyContainsDrafts && CanViewDraft(documentBeingViewed))
            {
                canViewDocumentData = true;
            }
            else if (!documentBeingViewed.OnlyContainsDrafts &&
                     HasDocumentPermission(documentBeingViewed, documentBeingViewed.ViewPublishedMetadataPermission))
            {
                canViewDocumentData = true;
            }

            return canViewDocumentData;
        }

        /// <summary>
        /// Checks if the user the service is for has collaboration rights on a draft document.
        /// </summary>
        /// <param name="documentWithDraft">Document containing a draft revision.</param>
        /// <returns>True if user is a collaborator within an active collaboration on the draft for the document, false otherwise.</returns>
        /// <exception cref="NullReferenceException">Thrown if the passed document does not contain a draft revision.</exception>
        private bool UserIsDraftCollaborator(IDocument documentWithDraft)
        {
            return GetActiveCollaboratorsForDocument(documentWithDraft)
                .Any(collaborator => collaborator.User.Id == User.Id);
        }

        /// <summary>
        /// Gets any collaborators associated with the active collaboration of a draft document.
        /// </summary>
        /// <param name="documentWithDraft">Document containing the draft revision.</param>
        /// <returns>Enumerable of collaborators that are associated with the active collaborators of the draft.</returns>
        private IEnumerable<Collaborator> GetActiveCollaboratorsForDocument(IDocument documentWithDraft)
        {
            var activeCollaborators = new List<Collaborator>();

            var activeCollaboration = documentWithDraft.GetUnpublishedRevision()?.ActiveCollaboration;
            if (activeCollaboration != null)
            {
                activeCollaborators = activeCollaboration.Collaborators.ToList();
            }

            return activeCollaborators;
        }
    }
}
