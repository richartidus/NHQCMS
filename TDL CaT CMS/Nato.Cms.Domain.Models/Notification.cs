using System;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a notification.
    /// </summary>
    public class Notification : DataStoreEntityBase
    {
        /// <summary>
        /// The categories that can be assigned to a notification.
        /// </summary>
        public enum Categories
        {
            Action = 0,

            Information = 1
        }

        /// <summary>
        /// Member variable for <see cref="Action"/> property
        /// </summary>
        private string m_Action = string.Empty;

        private int? m_ActionId = null;

        /// <summary>
        /// Member variable for <see cref="Category"/> property
        /// </summary>
        private Categories m_Category = default(Categories);

        /// <summary>
        /// Member variable for <see cref="Controller"/> property
        /// </summary>
        private string m_Controller = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Message"/> property
        /// </summary>
        private string m_Message = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Read"/> property
        /// </summary>
        private bool m_Read = false;

        /// <summary>
        /// Member variable for <see cref="Time"/> property
        /// </summary>
        private DateTime m_Time = default(DateTime);

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private else lazy loading breaks!
        /// </summary>
        protected Notification()
        {
        }

        /// <summary>
        /// Constructor for Notification
        /// </summary>
        /// <param name="id">Database ID of the Notification</param>
        public Notification(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// The user the notification belongs to.
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// The time the notification was created at.
        /// </summary>
        public DateTime Time
        {
            get { return m_Time; }
            set { m_Time = value; }
        }

        /// <summary>
        /// The category this notification is in.
        /// </summary>
        public Categories Category
        {
            get { return m_Category; }
            set { m_Category = value; }
        }

        /// <summary>
        /// The message of the notification.
        /// </summary>
        public string Message
        {
            get
            {
                return m_Message;
            }

            set
            {
                var trimValue = value.Trim();

                if (trimValue == string.Empty)
                {
                    throw new ArgumentException("Message cannot be empty.");
                }

                m_Message = trimValue;
            }
        }

        /// <summary>
        /// The controller the notification is related to. Used in links.
        /// </summary>
        public string Controller
        {
            get
            {
                return m_Controller;
            }

            set
            {
                var trimValue = value;
                if (!string.IsNullOrEmpty(trimValue))
                {
                    trimValue = value.Trim();
                }

                m_Controller = trimValue;
            }
        }

        /// <summary>
        /// The action the notification is related to. Used in links.
        /// </summary>
        public string Action
        {
            get
            {
                return m_Action;
            }

            set
            {
                var trimValue = value;
                if (!string.IsNullOrEmpty(trimValue))
                {
                    trimValue = value.Trim();
                }

                m_Action = trimValue;
            }
        }

        /// <summary>
        /// Has the notification been read
        /// </summary>
        public bool Read
        {
            get { return m_Read; }
            set { m_Read = value; }
        }

        public int? ActionId
        {
            get { return m_ActionId; }
            set { m_ActionId = value; }
        }
    }
}
