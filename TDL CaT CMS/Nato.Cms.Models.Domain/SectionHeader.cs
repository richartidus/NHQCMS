using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a Section Header (int is the Id passed to the parent class, 
    /// thus we do not need to specify it in this object).
    /// </summary>
    public class SectionHeader : DataStoreEntityBase<SectionHeader, int>, Nato.Cms.Models.Domain.ISectionHeader
    {
        #region Constructors
        // Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        protected SectionHeader() { }

        /// <summary>
        /// Overloaded when we want to update an existing entity in the database.
        /// </summary>
        /// <param name="Id">The Id of the entity that we want to update within the database.</param>
        public SectionHeader(Int32 Id = default(Int32)):base(Id) { }
        #endregion

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private String m_Name = String.Empty;

        [ForeignKey("Meeting")]
        public Int32 MeetingId { get; set; }

        /// <summary>
        /// The name of the Section Header(s) as visible in the dropdown menu on the view.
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
                    throw new ArgumentNullException("Section Header Null");

                if (String.IsNullOrWhiteSpace(value)) // Check If the string is being accessed without first being set.
                    throw new ArgumentException("Section Header Blank");

                value = value.Trim();      // Get rid of the white space from the start and end of the input data.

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
        /// <summary>
        /// A Meeting can have many section headers.
        /// A Section Header belongs to one Meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }
        #endregion
    }
}
