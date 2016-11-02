using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Models
{
    public class AgendaItem
        : DataStoreEntityBase,
            IAgendaModel
    {
        /// <summary>
        /// <see cref="BaseAction.Position"/> to use for the first <see cref="AgendaAction"/> added to
        /// <see cref="MeetingActions"/>.
        /// </summary>
        public const int StartingActionReferencePosition = 1;

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Allows us to access the Section Headers Foreign Key.
        /// </summary>
        [ForeignKey("Section_Header")]
        public int SectionHeaderId { get; set; }

        /// <summary>
        /// The name of the Agenda Item(s) as visible in the drop down menu on the view.
        /// Throws:
        ///         ArgumentNullException on null values of m_Name.
        ///         ArgumentException on empty string values of m_Name.
        /// </summary>
        public string Name
        {
            get
            {
                // Fetch the private member and return it.
                return m_Name;
            }

            set
            {
                if (value == null)
                {
                    // Make sure that we are actually being passed a value.
                    throw new ArgumentNullException("Name");
                }

                value = value.Trim(); // Get rid of the white space from the start and end of the input data.

                if (value == string.Empty)
                {
                    // Check If the string is being accessed without first being set.
                    throw new ArgumentException("Name");
                }

                m_Name = value; // If all is good, return the value.
            }
        }

        /// <summary>
        /// The relative position that the <see cref="Name"/> will appear in the drop down list on the view.
        /// </summary>
        public int Position { get; set; }

        #region Constructors

        // Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        protected AgendaItem()
        {
        }

        /// <summary>
        /// Constructor that allows the setting of the Id. Normally this is private set but we need to set
        /// it in an object if we want the Save method to update the entity in the database.
        /// </summary>
        /// <param name="Id">The Id of the entity that we want to update within the database.</param>
        public AgendaItem(int Id = default(int))
            : base(Id)
        {
        }

        #endregion

        #region object links

        // These will be populated soon.
        // ToDo:
        // Meeting Actions,
        // ActionItems.
        public virtual AgendaSectionHeader Section_Header { get; set; }

        public virtual ICollection<AgendaReference> References { get; set; }

        public virtual ICollection<AgendaAction> MeetingActions { get; set; }
            = new List<AgendaAction>();

        /// <summary>
        /// Gets or sets the list of <see cref="AgendaActionItem"/> that belong to this agenda item.
        /// </summary>
        public virtual ICollection<AgendaActionItem> AgendaActionItems { get; set; }

        #endregion

        /// <summary>
        /// Gets the next <see cref="BaseAction.Position"/> for a new action being added to
        /// <see cref="MeetingActions"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="AgendaAction"/> within this item.</returns>
        public int GetNextActionPosition()
        {
            var nextActionPosition = StartingActionReferencePosition;

            if (MeetingActions.Any())
            {
                nextActionPosition = MeetingActions.Max(agendaAction => agendaAction.Position) + 1;
            }

            return nextActionPosition;
        }

        /// <summary>
        /// Gets the next <see cref="BaseReference.Position"/> for a new reference being added to
        /// <see cref="References"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="AgendaReference"/> within this item.</returns>
        public int GetNextReferencePosition()
        {
            var nextReferencePosition = StartingActionReferencePosition;

            if (References.Any())
            {
                nextReferencePosition = References.Max(agendaReference => agendaReference.Position) + 1;
            }

            return nextReferencePosition;
        }
    }
}
