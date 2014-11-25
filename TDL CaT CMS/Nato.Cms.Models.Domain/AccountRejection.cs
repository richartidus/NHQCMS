using System;

namespace Nato.Cms.Models.Domain
{
    public class AccountRejection : DataStoreEntityBase<AccountRejection, int>
    {
        /// <summary>
        /// Member variable for the <see cref="RejectorRole"/> property
        /// </summary>
        private Account.Roles m_RejectorRole;

        /// <summary>
        /// Member variable for the <see cref="Reason"/> property
        /// </summary>
        private string m_Reason = string.Empty;

        /// <summary>
        /// The account the rejection is for.
        /// Used to configure 1:1 relationship in the Fluent API.
        /// </summary>
        public virtual Account Account { get; set; }

        /// <summary>
        /// The user which rejected the account.
        /// </summary>
        public virtual User Rejector { get; set; }

        /// <summary>
        /// The role of the user which rejected the account.
        /// </summary>
        public Account.Roles RejectorRole {
            get
            {
                return m_RejectorRole;
            }
            set
            {
                m_RejectorRole = value;
            }
        }

        /// <summary>
        /// The reason the account was rejected.
        /// </summary>
        public string Reason {
            get
            {
                return m_Reason;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Reason cannot be null.");
                }
                else if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Reason cannot be blank.");
                }
                
                value = value.Trim();
                m_Reason = value;
            }
        }
    }
}
