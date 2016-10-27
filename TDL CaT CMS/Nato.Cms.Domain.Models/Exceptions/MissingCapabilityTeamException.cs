using System;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception thrown when attempting to set <see cref="Ac322Document.SubordinateGroup"/> when
    /// <see cref="Ac322Document.CapabilityTeam"/> is null.
    /// </summary>
    [Serializable]
    public class MissingCapabilityTeamException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MissingCapabilityTeamException"/> class.
        /// </summary>
        public MissingCapabilityTeamException()
            : base($"Cannot set {nameof(Ac322Document.SubordinateGroup)} when {nameof(Ac322Document.CapabilityTeam)} is null.")
        {
        }
    }
}
