using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Exception thrown when two <see cref="BaseAgendaItemElement{T}"/> entities were expected to have the same parent
    /// agenda item.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="BaseAgendaItemElement{T}"/> that mismatched.</typeparam>
    public class DifferentAgendaItemException<T> : Exception
        where T: BaseAgendaItemElement<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DifferentAgendaItemException{T}"/> class.
        /// </summary>
        /// <param name="elementA">First <see cref="BaseAgendaItemElement{T}"/> with mismatching parent.</param>
        /// <param name="elementB">Second <see cref="BaseAgendaItemElement{T}"/> with mismatching parent.</param>
        public DifferentAgendaItemException(BaseAgendaItemElement<T> elementA, BaseAgendaItemElement<T> elementB)
            : base($"{nameof(BaseAgendaItemElement<T>)} entities are assigned to different parent agenda items.")
        {
            ElementA = elementA;
            ElementB = elementB;
        }

        /// <summary>
        /// Gets the <see cref="BaseAgendaItemElement{T}"/> which is assigned to a different agenda item than
        /// <see cref="ElementB"/>.
        /// </summary>
        public BaseAgendaItemElement<T> ElementA { get; private set; }

        /// <summary>
        /// Gets the <see cref="BaseAgendaItemElement{T}"/> which is assigned to a different agenda item than
        /// <see cref="ElementA"/>.
        /// </summary>
        public BaseAgendaItemElement<T> ElementB { get; private set; }
    }
}
