using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    public class SupportStaff : ParticipatingEntity
    {
        private const int ABBREVIATION_LENGTH = 3;

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        protected SupportStaff() : base(ABBREVIATION_LENGTH) { }

        public SupportStaff(string name, int id = default(int))
            : base(id, name, ABBREVIATION_LENGTH, ParticipatingEntityType.NatoBody)
        {

        }
    }
}
