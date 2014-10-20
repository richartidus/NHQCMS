using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Exception thrown when an entity is not found in the db matching selection criteria
    /// </summary>
    [Serializable]
    public class EntityNotFoundException : ApplicationException
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public EntityNotFoundException():base()
        {
            
        }
 

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception message</param>
        public EntityNotFoundException(string message):base(message)
        {
           
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="message">Exception Message</param>
        /// <param name="inner">Inner exception that caused this exception</param>
        public EntityNotFoundException(string message, Exception inner):base(message,inner)
        {
           
        }

        /// <summary>
        /// Serialisation constructor
        /// </summary>
        /// <param name="info">Serilalization information</param>
        /// <param name="context">Context to write to</param>
        protected EntityNotFoundException(SerializationInfo info, StreamingContext context):base(info,context)
        {
            
        }

    }
}
