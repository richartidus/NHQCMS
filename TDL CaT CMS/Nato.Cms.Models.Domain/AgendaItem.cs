using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class AgendaItem : DataStoreEntityBase<AgendaItem, int>, IAgendaItem
    {
        #region Constructors
        // Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        protected AgendaItem() { }

        /// <summary>
        /// Constructor that allows the setting of the Id. Normally this is private set but we need to set
        /// it in an object if we want the Save method to update the entity in the database.
        /// </summary>
        /// <param name="Id">The Id of the entity that we want to update within the database.</param>
        public AgendaItem(Int32 Id = default(Int32)) : base(Id) { }
        #endregion

        /// <summary>
        /// Allows us to access the Section Headers Foreign Key.
        /// </summary>
        [ForeignKey("Section_Header")]
        public Int32 SectionHeaderId { get; set; }

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private String m_Name = String.Empty;

        /// <summary>
        /// The name of the Agenda Item(s) as visible in the dropdown menu on the view.
        /// Throws: 
        ///         ArgumentNullException on null values of m_Name.
        ///         ArgumentException on empty string values of m_Name.
        /// </summary>
        public String Name
        {
            get
            {
                return m_Name;             // Fetch the private member and return it.
            }
            set
            {
                if (value == null)         // Make sure that we are actually being passed a value.
                    throw new ArgumentNullException("Name");

                value = value.Trim();      // Get rid of the white space from the start and end of the input data.

                if (value == String.Empty) // Check If the string is being accessed without first being set.
                    throw new ArgumentException("Name");

                m_Name = value;            // If all is good, return the value.
            }
        }

        /// <summary>
        /// The relative positon that the <see cref="Name"/> will appear in the dropdown list on the view.
        /// </summary>
        public Int32 Position { get; set; }

        /// <summary>
        /// If true, then the item is to be used in the next Agenda.
        /// </summary>
        public Boolean Use_Next_Agenda { get; set; }

        #region object links
        // These will be populated soon.
        // ToDo:
        //      References,
        //      Meeting Actions,
        //      ActionItems.
        public virtual SectionHeader Section_Header { get; set; }
        #endregion
    }
}
