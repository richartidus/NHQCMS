using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Generator for generating a number for a General Document.
    /// </summary>
    public class GeneralDocumentNumberGenerator : CapabilityTeamDocumentNumberGenerator
    {
        /// <summary>
        /// The <see cref="Group"/> that is used to generate the new document number.
        /// </summary>
        private Group _group;

        /// <summary>
        /// The date that is used to generate the new document number.
        /// </summary>
        private DateTimeOffset _date;

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentNumberGenerator"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit</param>
        public GeneralDocumentNumberGenerator(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Set the <see cref="DocumentOwner"/> for the generator.
        /// </summary>
        /// <param name="documentOwner">Document Owner for the generator.</param>
        /// <returns>Generator with the <see cref="DocumentOwner"/> set.</returns>
        public GeneralDocumentNumberGenerator SetDocumentOwner(DocumentOwner documentOwner)
        {
            Originator = documentOwner;
            return this;
        }

        /// <summary>
        /// Set the <see cref="Group"/> for the generator.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to set.</param>
        /// <returns>Generator with the <see cref="Group"/> set.</returns>
        public GeneralDocumentNumberGenerator SetGroup(Group group)
        {
            _group = group;
            return this;
        }

        /// <summary>
        /// Set the date for the generator.
        /// </summary>
        /// <param name="date">The date to set.</param>
        /// <returns>Generator with the date set.</returns>
        public GeneralDocumentNumberGenerator SetDate(DateTimeOffset date)
        {
            _date = date;
            return this;
        }

        /// <summary>
        /// Returns the next available document number.
        /// </summary>
        /// <returns>The next available document number.</returns>
        public override string GetNumber()
        {
            var documentNumberPrefix = $"{_group.DocumentPrefix}-{Originator.Abbreviation}-DOC{_date.ToString("yyyyMMdd")}";

            return documentNumberPrefix;
        }
    }
}
