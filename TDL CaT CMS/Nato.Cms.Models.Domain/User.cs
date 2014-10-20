using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    class User
    {
        private string m_LastName = string.Empty;
        private string m_FirstName = string.Empty;
        private string m_Organisation = string.Empty;
        private string m_Position = string.Empty;
        private string m_Email = string.Empty;
        private string m_AdditionalEmail = string.Empty;
        private string m_Phone = string.Empty;
        private string m_NsnDsn = string.Empty;
        private string m_Fax = string.Empty;
        private string m_AdditionalAddressInfo = string.Empty;
        private string m_Street = string.Empty;
        private string m_HouseNo = string.Empty;
        private string m_City = string.Empty;
        private string m_ZipCode = string.Empty;
        private string m_State = string.Empty;
        private string m_Country = string.Empty;

        public virtual Group Group { get; set; }
        public virtual NatoRankTitle NatoRankTitle { get; set; }
        public virtual Nation Nationality { get; set; }
    }
}
