using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for managing global roles throughout the system
    /// </summary>
    public class CmsGlobalRoleManageViewModel
    {
        /// <summary>
        /// Id of the Director User 
        /// </summary>
        public int DirectorUserId { get; set; }

        /// <summary>
        /// Name of the Director User
        /// </summary>
        public string DirectorName { get; set; }

        /// <summary>
        /// Id of the Deputy Director
        /// </summary>
        public int DeputyDirectorId { get; set; }

        /// <summary>
        /// Name of the Deputy Director
        /// </summary>
        public string DeputyDirectorName { get; set; }

        /// <summary>
        /// User Id of the Chairman
        /// </summary>
        public int ChairmanId { get; set; }

        /// <summary>
        /// Name of the Chairman User
        /// </summary>
        public string ChairmanName { get; set; }

      

    }
}