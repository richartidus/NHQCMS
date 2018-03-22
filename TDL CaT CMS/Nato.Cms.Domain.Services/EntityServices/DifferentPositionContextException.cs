using System;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Exception thrown when two <see cref="IScopedPositionalEntity"/> objects were expected to have the same
    /// <see cref="IScopedPositionalEntity.PositionScope"/>.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="IScopedPositionalEntity"/> that mismatched.</typeparam>
    public class DifferentPositionContextException<T> : Exception
        where T : IScopedPositionalEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DifferentPositionContextException{T}"/> class.
        /// </summary>
        /// <param name="entityA">First <see cref="IScopedPositionalEntity"/> with mismatching context.</param>
        /// <param name="entityB">Second <see cref="IScopedPositionalEntity"/> with mismatching context.</param>
        public DifferentPositionContextException(T entityA, T entityB)
            : base($"{nameof(T)} entities have different {nameof(IScopedPositionalEntity.PositionScope)} values.")
        {
            EntityA = entityA;
            EntityB = entityB;
        }

        /// <summary>
        /// Gets the <see cref="IScopedPositionalEntity"/> which is assigned to a different
        /// <see cref="IScopedPositionalEntity.PositionScope"/> than <see cref="EntityB"/>.
        /// </summary>
        public IScopedPositionalEntity EntityA { get; private set; }

        /// <summary>
        /// Gets the <see cref="IScopedPositionalEntity"/> which is assigned to a different
        /// <see cref="IScopedPositionalEntity.PositionScope"/> than <see cref="EntityA"/>.
        /// </summary>
        public IScopedPositionalEntity EntityB { get; private set; }
    }
}
