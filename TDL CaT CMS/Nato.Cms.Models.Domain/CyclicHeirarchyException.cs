using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Thrown when the proposed heirarchy change would result in a cyclic heirarchy
    /// </summary>
    [Serializable]
    public class CyclicHeirarchyException:ApplicationException
    {
         /// <summary>
        /// Default constructor
        /// </summary>
        public CyclicHeirarchyException():base()
        {
            
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception message</param>
        public CyclicHeirarchyException(string message):base(message)
        {
           
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception Message</param>
        /// <param name="inner">Inner exception that caused this exception</param>
        public CyclicHeirarchyException(string message, Exception inner):base(message,inner)
        {
           
        }

        /// <summary>
        /// Serialisation constructor
        /// </summary>
        /// <param name="info">Serilalization information</param>
        /// <param name="context">Context to write to</param>
        protected CyclicHeirarchyException(SerializationInfo info, StreamingContext context):base(info,context)
        {
            
        }
    }
}
