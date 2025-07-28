using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision;
using System.Linq;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs.DgwmRevision
{
    /// <summary>
    /// Updates metadata between an AC/322 Document and the CMS data store.
    /// </summary>
    internal class Ac322DocumentSync : BaseMetadataSync<Ac322DocumentMetadata>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentSync"/> class.
        /// </summary>
        /// <param name="revision">The revision of the document.</param>
        /// <param name="metadataHandler">Handler for the metadata in the document.</param>
        public Ac322DocumentSync(Revision revision, Ac322DocumentMetadata metadataHandler)
            : base(revision, metadataHandler)
        {
        }

        /// <summary>
        /// Gets the document model the revision is associated with.
        /// </summary>
        private Ac322Document Ac322Document => Revision.Document as Ac322Document;

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected override void SyncAdditionalMetadata(bool prioritizeCms = false)
        {
            SetMetadataProperty(
                GetAc322DocumentTypeValue(),
                MetadataHandler,
                handler => handler.Ac322DocumentType);

            SyncMetadataProperty(
                Revision,
                revision => revision.DocumentNumber,
                handler => handler.DocumentNumbers,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                GetInvitedSuffix(),
                MetadataHandler,
                handler => handler.DocumentNumberSuffix);

            SyncMetadataProperty(
                Ac322Document,
                ac322Document => ac322Document.DocumentHeader,
                handler => handler.GroupIdentification,
                GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

            SyncMetadataProperty(
                Ac322Document,
                ac322Document => ac322Document.Title,
                handler => handler.DocumentSubject,
                GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseCmsDataStoreProperty, prioritizeCms));

            SetMetadataProperty(
                Ac322Document.FormattedAction(),
                MetadataHandler,
                handler => handler.SilenceProcedure);

            SetMetadataProperty(
                Ac322Document,
                MetadataHandler,
                handler => handler.DocumentReferences);

            SetMetadataProperty(
                Ac322Document.FormattedAnnexes(),
                MetadataHandler,
                handler => handler.DocumentAnnexes);

            SetMetadataProperty(
                Ac322Document.FormattedEnclosures(),
                MetadataHandler,
                handler => handler.DocumentEnclosures);

            SetMetadataProperty(
                Ac322Document,
                MetadataHandler,
                handler => handler.DocumentEnclosureAnnex);

            SetMetadataProperty(
                GetSignatureHeader(),
                MetadataHandler,
                handler => handler.SignatureHeader);

            SetMetadataPropertyIfNull(
                "English",
                MetadataHandler,
                handler => handler.OriginalLanguage);

            SetMetadataPropertyIfNull(
                "Insert signature here...",
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataProperty(
                Ac322Document.FormattedActionOfficers(),
                MetadataHandler,
                handler => handler.ActionOfficerName);

            SetMetadataProperty(
                Ac322Document.HeaderLogo,
                MetadataHandler,
                handler => handler.ImsHeaderLogo);

            SetMetadataProperty(
                GetFirstSignatory(),
                MetadataHandler,
                handler => handler.SignatureBlock);

            SetMetadataProperty(
                GetSecondSignatory(),
                MetadataHandler,
                handler => handler.SignatureBlock1);

            SetMetadataProperty(
                GetThirdSignatory(),
                MetadataHandler,
                handler => handler.SignatureBlock2);
        }

        /// <summary>
        /// Gets the first signatory.
        /// </summary>
        /// <returns>String to display in the first signatory block.</returns>
        protected string GetFirstSignatory()
        {
            var signatureBlock = "Signed\nInsert signature here...";

            if (Ac322Document.Group.Accounts.Where(account => account.AdditionalAccountRole?.Role == AdditionalRole.Secretary).Count() > 0)
            {
                var signatory = Ac322Document.Group.Accounts.Where(account => account.AdditionalAccountRole?.Role == AdditionalRole.Secretary).Select(account => account.User).ToList()[0];
                signatureBlock = GetSignatureBlock(signatory);
            }

            return signatureBlock;
        }

        /// <summary>
        /// Gets the second signatory.
        /// </summary>
        /// <returns>String to display in the second signatory block.</returns>
        protected string GetSecondSignatory()
        {
            var signatureBlock = string.Empty;

            if (Ac322Document.MultiRefs.Count() > 0)
            {
                signatureBlock = "Signed\nInsert signature here...";

                if (Ac322Document.MultiRefs.First().Accounts.Where(account => account.AdditionalAccountRole?.Role == AdditionalRole.Secretary).Count() > 0)
                {
                    var signatory = Ac322Document.MultiRefs.First().Accounts.Where(account => account.AdditionalAccountRole?.Role == AdditionalRole.Secretary).Select(account => account.User).ToList()[0];
                    signatureBlock = GetSignatureBlock(signatory);
                }
            }

            return signatureBlock;
        }

        /// <summary>
        /// Gets the third signatory.
        /// </summary>
        /// <returns>String to display in the third signatory block.</returns>
        protected string GetThirdSignatory()
        {
            var signatureBlock = string.Empty;

            if (Ac322Document.MultiRefs.Count > 1)
            {
                signatureBlock = "Signed\nInsert signature here...";

                if (Ac322Document.MultiRefs.Skip(1).First().Accounts.Where(account => account.AdditionalAccountRole?.Role == AdditionalRole.Secretary).Count() > 0)
                {
                    var signatory = Ac322Document.MultiRefs.Skip(1).First().Accounts.Where(account => account.AdditionalAccountRole?.Role == AdditionalRole.Secretary).Select(account => account.User).ToList()[0];
                    signatureBlock = GetSignatureBlock(signatory);
                }
            }

            return signatureBlock;
        }

        /// <summary>
        /// Gets a SignatureBlock string.
        /// </summary>
        /// <param name="signatory">The <see cref="User"/> who is the signatory.</param>
        /// <returns>String to display in the SignatureBlock.</returns>
        protected string GetSignatureBlock(User signatory)
        {
            var signatureBlock = "Signed\n";
            signatureBlock += signatory.FirstName.Substring(0, 1).ToUpper()
                + ". "
                + signatory.LastName.ToUpper()
                + "\n";

            if (signatory.MilitaryService != null)
            {
                signatureBlock += signatory.NatoRankTitle
                    + ", "
                    + signatory.Nationality
                    + " "
                    + signatory.MilitaryService.Name;
            }
            else
            {
                signatureBlock += signatory.Nationality
                    + " Civ";
            }

            return signatureBlock;
        }

        /// <summary>
        /// Gets a SignatureHeader string.
        /// </summary>
        /// <returns>String to display in the SignatureHeader.</returns>
        protected string GetSignatureHeader()
        {
            var signatureHeader = "Note by the Secretary";

            if (Ac322Document.MultiRefs.Count > 0)
            {
                signatureHeader = "Note by Secretaries";
            }

            return signatureHeader;
        }

        /// <summary>
        /// Gets the base document for the AC/322 document.
        /// </summary>
        /// <param name="ac322Document">Document to get the base of.</param>
        /// <returns>Base document for the passed document.</returns>
        private static Ac322Document GetAc322BaseDocument(Ac322Document ac322Document)
        {
            if (ac322Document.RelatedDocument == null)
            {
                return ac322Document;
            }
            else
            {
                return GetAc322BaseDocument(ac322Document.RelatedDocument);
            }
        }

        /// <summary>
        /// Gets the string to use for <see cref="Ac322DocumentMetadata.DocumentNumberSuffix"/>.
        /// </summary>
        /// <returns>" (INV)" if document involves invited nations. Blank string otherwise.</returns>
        private string GetInvitedSuffix()
        {
            var invitedSuffix = string.Empty;

            if (Ac322Document.Invited)
            {
                invitedSuffix = " (INV)";
            }

            return invitedSuffix;
        }

        /// <summary>
        /// Gets the type of the AC/322 document.
        /// </summary>
        /// <returns>Type of the AC/322 document</returns>
        private string GetAc322DocumentTypeValue()
        {
            var baseDocument = GetAc322BaseDocument(Ac322Document);
            return EnumHelper.GetValueDisplayName<Ac322DocumentSubType>(baseDocument.SubType);
        }
    }
}
