using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Generates document numbers for <see cref="CommentSheet"/>s.
    /// </summary>
    public class CommentSheetNumberGenerator : CapabilityTeamDocumentNumberGenerator
    {
        /// <summary>
        /// Change proposal the comment sheet is for (if single document).
        /// </summary>
        private ChangeProposal _changeProposal;

        /// <summary>
        /// Change proposal group the comment sheet will be for (if multi document).
        /// </summary>
        private ChangeProposalGroupBase _changeProposalGroupBase;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentSheetNumberGenerator"/> class.
        /// </summary>
        /// <param name="unitOfWork">unit of work to be used by the generator</param>
        public CommentSheetNumberGenerator(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Sets the change proposal the comment sheet is for (if single document).
        /// </summary>
        /// <param name="changeProposal">Change proposal the comment sheet is for (if single document).</param>
        /// <returns>Updated generator.</returns>
        public CommentSheetNumberGenerator SetChangeProposal(ChangeProposal changeProposal)
        {
            _changeProposal = changeProposal;
            return this;
        }

        /// <summary>
        /// Sets the change proposal group the comment sheet is for (if multi document).
        /// </summary>
        /// <param name="changeProposalGroupBase">Change proposal group the comment sheet is for (if multi document).</param>
        /// <returns>Updated generator.</returns>
        public CommentSheetNumberGenerator SetChangeProposalGroupBase(ChangeProposalGroupBase changeProposalGroupBase)
        {
            _changeProposalGroupBase = changeProposalGroupBase;
            return this;
        }

        /// <summary>
        /// Generates the number for a document.
        /// </summary>
        /// <returns>Generated number for the document.</returns>
        public override string GetNumber()
        {
            var documentNumber = default(string);

            if (_changeProposal != null)
            {
                documentNumber = string.Format(
                    "{0}-{1}-C-M{2}",
                    _changeProposal.GetLatestPublishedRevision().DocumentNumberForRevision,
                    Originator.Abbreviation,
                    Meeting.Number);
            }
            else
            {
                documentNumber = string.Format(
                    "{0}-{1}-C-M{2}",
                    _changeProposalGroupBase.DocumentNumberPrefix,
                    Originator.Abbreviation,
                    Meeting.Number);
            }

            return documentNumber;
        }

        /// <summary>
        /// Gets the number for a specific revision of a document.
        /// </summary>
        /// <returns>Generated number for a revision of a document.</returns>
        public override string GetDocumentNumberForRevision()
        {
            var documentNumberForRevision = GetNumber();

            if (_revisionNumber > 0)
            {
                documentNumberForRevision = $"{documentNumberForRevision}-R{_revisionNumber}";
            }

            return documentNumberForRevision;
        }
    }
}
