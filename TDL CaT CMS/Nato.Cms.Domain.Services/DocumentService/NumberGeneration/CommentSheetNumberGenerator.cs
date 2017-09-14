using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Generates document numbers for <see cref="CommentSheet"/>s.
    /// </summary>
    public class CommentSheetNumberGenerator : CapabilityTeamDocumentNumberGenerator
    {
        private ChangeProposal _changeProposal;

        private ChangeProposalGroupBase _changeProposalGroupBase;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentSheetNumberGenerator"/> class.
        /// </summary>
        /// <param name="unitOfWork">unit of work to be used by the generator</param>
        public CommentSheetNumberGenerator(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public CommentSheetNumberGenerator SetChangeProposal(ChangeProposal changeProposal)
        {
            _changeProposal = changeProposal;

            return this;
        }

        public CommentSheetNumberGenerator SetChangeProposalGroupBase(ChangeProposalGroupBase changeProposalGroupBase)
        {
            _changeProposalGroupBase = changeProposalGroupBase;

            return this;
        }

        /// <summary>
        /// Gets document number
        /// </summary>
        /// <returns></returns>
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

        public override string GetDocumentNumberForRevision()
        {
            return GetNumber();
        }
    }
}
