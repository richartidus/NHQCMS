using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Generator for generating a number for a General Document.
    /// </summary>
    public class GeneralDocumentNumberGenerator : IDocumentNumberGenerator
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
        /// The participating entity of the user who is generating the number.
        /// </summary>
        private DocumentOwner _participatingEntity;

        /// <summary>
        /// Set the <see cref="DocumentOwner"/> for the generator.
        /// </summary>
        /// <param name="documentOwner">Document Owner for the generator.</param>
        /// <returns>Generator with the <see cref="DocumentOwner"/> set.</returns>
        public GeneralDocumentNumberGenerator SetDocumentOwner(DocumentOwner documentOwner)
        {
            _participatingEntity = documentOwner;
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
        public string GetNumber()
        {
            Validate();

            return $"{_group.DocumentPrefix}-{_participatingEntity.Abbreviation}-DOC{_date:yyyyMMdd}";
        }

        /// <summary>
        /// Gets the document number for the specific revision the number is being generated for.
        /// </summary>
        /// <returns>Document number for the revision.</returns>
        public string GetDocumentNumberForRevision()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Validate that the generator is in a valid state to generate.
        /// </summary>
        private void Validate()
        {
            if (_group == null)
            {
                throw new BuilderException("Group cannot be null.", nameof(SetGroup));
            }

            if (_participatingEntity == null)
            {
                throw new BuilderException("Participating Entity cannot be null.", nameof(SetDocumentOwner));
            }

            if (Equals(_date, default(DateTimeOffset)) == false)
            {
                throw new BuilderException("Date cannot be null.", nameof(SetDate));
            }

        }
    }
}
