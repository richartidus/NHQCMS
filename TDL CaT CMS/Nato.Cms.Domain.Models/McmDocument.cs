using System;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an MCM Document.
    /// </summary>
    public class McmDocument : ImsDocument
    {
        /// <summary>
        /// The minimum value for the sequence number part of the document number.
        /// </summary>
        public const int SequenceNumberMinimum = 1;

        /// <summary>
        /// The maximum value for the sequence number part of the document number.
        /// </summary>
        public const int SequenceNumberMaximum = 9999;

        /// <summary>
        /// The minimum value for the <see cref="TteNumber"/> property.
        /// </summary>
        public const int TteNumberMinimum = 0;

        /// <summary>
        /// The maximum value for the <see cref="TteNumber"/> property.
        /// </summary>
        /// <remarks>TTE number cannot exceed 6 digits.</remarks>
        public const int TteNumberMaximum = 999999;

        /// <summary>
        /// Member variable for the <see cref="TteNumber"/> property.
        /// </summary>
        private int? _tteNumber;

        /// <summary>
        /// Initializes a new instance of the <see cref="McmDocument"/> class.
        /// </summary>
        /// <param name="originatingUser">User that created the document.</param>
        /// <param name="documentNumberBase">Immutable part of the document number.</param>
        /// <param name="originator">Originator of the document.</param>
        /// <param name="type">Type of document.</param>
        /// <param name="id">Id of the document.</param>
        /// <param name="targetSubstructure">Group document is being submitted to.</param>
        public McmDocument(
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int))
            : base(targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="McmDocument"/> class.
        /// </summary>
        /// <remarks>Constructor for Entity Framework.</remarks>
        protected McmDocument()
        {
        }

        /// <summary>
        /// Gets or sets the TTE number of the document.
        /// </summary>
        /// <remarks>
        /// - Optional and can be null.
        /// - Must be positive.
        /// - Cannot exceed 6 digits.
        /// </remarks>
        public int? TteNumber
        {
            get
            {
                return _tteNumber;
            }

            set
            {
                if (value < TteNumberMinimum || value > TteNumberMaximum)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(TteNumber),
                        $"{nameof(TteNumber)} must be between {TteNumberMinimum} and {TteNumberMaximum}.");
                }

                _tteNumber = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public override PaperType PaperType => PaperType.MCM;

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public override bool CanStartCollaborationOnDocument(User user)
        {
            return OriginatingUser.Id == user.Id;
        }
    }
}
