using System;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Exception thrown when two <see cref="IPositionalEntity"/> objects were expected to have the same
    /// <see cref="IPositionalEntity.PositionContext"/>.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="IPositionalEntity"/> that mismatched.</typeparam>
    public class DifferentPositionContextException<T> : Exception
        where T : IPositionalEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DifferentPositionContextException{T}"/> class.
        /// </summary>
        /// <param name="entityA">First <see cref="IPositionalEntity"/> with mismatching context.</param>
        /// <param name="entityB">Second <see cref="IPositionalEntity"/> with mismatching context.</param>
        public DifferentPositionContextException(T entityA, T entityB)
            : base($"{nameof(T)} entities have different {nameof(IPositionalEntity.PositionContext)} values.")
        {
            EntityA = entityA;
            EntityB = entityB;
        }

        /// <summary>
        /// Gets the <see cref="IPositionalEntity"/> which is assigned to a different
        /// <see cref="IPositionalEntity.PositionContext"/> than <see cref="EntityB"/>.
        /// </summary>
        public IPositionalEntity EntityA { get; private set; }

        /// <summary>
        /// Gets the <see cref="IPositionalEntity"/> which is assigned to a different
        /// <see cref="IPositionalEntity.PositionContext"/> than <see cref="EntityA"/>.
        /// </summary>
        public IPositionalEntity EntityB { get; private set; }
    }
}
