using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Models.Domain.Interfaces;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a Section Header (int is the Id passed to the parent class,
    /// thus we do not need to specify it in this object).
    /// </summary>
    public class SectionHeader
        : DataStoreEntityBase,
            IAgendaModel
    {
        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string m_Name = string.Empty;

        // Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        protected SectionHeader()
        {
        }

        /// <summary>
        /// Overloaded when we want to update an existing entity in the database.
        /// </summary>
        /// <param name="Id">The Id of the entity that we want to update within the database.</param>
        public SectionHeader(int Id = default(int))
            : base(Id)
        {
        }

        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// The name of the Section Header(s) as visible in the drop down menu on the view.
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
                    throw new ArgumentNullException("Section Header Null");
                }

                if (string.IsNullOrWhiteSpace(value))
                {
                    // Check If the string is being accessed without first being set.
                    throw new ArgumentException("Section Header Blank");
                }

                value = value.Trim(); // Get rid of the white space from the start and end of the input data.

                m_Name = value; // If all is good, return the value.
            }
        }

        /// <summary>
        /// A Meeting can have many section headers.
        /// A Section Header belongs to one Meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        public virtual ICollection<AgendaItem> AgendaItems { get; set; }

        /// <summary>
        /// The relative position that the <see cref="Name"/> will appear in the drop down list on the view.
        /// </summary>
        public int Position { get; set; }
    }
}
