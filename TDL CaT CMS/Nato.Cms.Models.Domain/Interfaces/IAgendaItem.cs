using System;
namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Interface for an Agenda Item used by both the Agenda and Report.
    /// All Agenda Items must extend this Interface.
    /// </summary>
    public interface IAgendaItem
    {
        /// <summary>
        /// Name of the Agenda Item.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// Position that the Agenda Item will sit in the list.
        /// </summary>
        int Position { get; set; }

        /// <summary>
        /// An Agenda Item has many Section Headers.
        /// </summary>
        SectionHeader Section_Header { get; set; }

        /// <summary>
        /// Used to store the Foreign Key to the Section Header.
        /// </summary>
        int SectionHeaderId { get; set; }
    }
}