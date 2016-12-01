using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Generator for generating a number for a General Document.
    /// </summary>
    public class GeneralDocumentNumberGenerator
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
        /// The title that is used to generate the new document number.
        /// </summary>
        private string _title;

        /// <summary>
        /// The unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// The participating entity of the user who is generating the number.
        /// </summary>
        private DocumentOwner _participatingEntity;

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentNumberGenerator"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit</param>
        public GeneralDocumentNumberGenerator(UnitOfWork unitOfWork)
        {
            unitOfWork.EnsureNotNull(nameof(unitOfWork));
            _unitOfWork = unitOfWork;
        }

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
        /// Set the title for the generator.
        /// </summary>
        /// <param name="title">The title to set.</param>
        /// <returns>Generator with the title set.</returns>
        public GeneralDocumentNumberGenerator SetTitle(string title)
        {
            _title = title;
            return this;
        }

        /// <summary>
        /// Returns the next available document number.
        /// </summary>
        /// <returns>The next available document number.</returns>
        public string GetNumber()
        {
            Validate();
            var documentNumber = $"{_group.DocumentPrefix}-{_participatingEntity.Abbreviation}-DOC{_date.ToString("yyyyMMdd")}";

            if (_title != null)
            {
                documentNumber = $"{documentNumber}-{_title}";
            }

            return documentNumber;
        }

        /// <summary>
        /// Validate that the generator is in a valid state to generate.
        /// </summary>
        private void Validate()
        {
            if (_group == null)
            {
                throw new BuilderException("Group cannot be null.", nameof(Group));
            }

            if (_participatingEntity == null)
            {
                throw new BuilderException("Participating Entity cannot be null.", nameof(DocumentOwner));
            }

            if (_date == null)
            {
                throw new BuilderException("Participating Entity cannot be null.", nameof(DocumentOwner));
            }

        }
    }
}
