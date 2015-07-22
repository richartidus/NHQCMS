using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Enum of different document number generation methods possible
    /// </summary>
    [DefaultValue(GroupType.CATLevel)]
    public enum GroupType:byte
    {
        /// <summary>
        /// For groups that have a type that does not match any other criteria
        /// </summary>
        [Display(Name ="None")]
        None=0,
        /// <summary>
        /// For board level group
        /// </summary>
        [Display(Name = "C3 Board")]
        Board=1,

        /// <summary>
        /// for groups at CaP level
        /// </summary>
        [Display(Name = "CaP")]
        CAP=2,

        /// <summary>
        /// For groups at the CaT level
        /// </summary>
        [Display(Name = "CaT Level")]
        
        CATLevel=3,

        /// <summary>
        /// For NHQC3S groups
        /// </summary>
        [Display(Name = "NHQC3S")]
        NHQC3S=4,

        /// <summary>
        /// For ISTAM group
        /// </summary>
        [Display(Name = "ISTAM")]
        ISTAM=5,

    }
}
