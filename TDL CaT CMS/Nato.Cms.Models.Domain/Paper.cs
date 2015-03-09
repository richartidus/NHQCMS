using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a paper within the CMS
    /// </summary>
    public class Paper//:Document
    {

        /// <summary>
        /// The type of paper
        /// </summary>
        public PaperType Type { get; private set; }


        public Paper(PaperType type)
        {
            Type = type;
        }


    }

    /// <summary>
    /// The type of paper
    /// </summary>
    public enum PaperType : int
    {
        [Display(Name = "Working Paper")]
        WorkingPaper =1,
        
        [Display(Name = "Information Paper")]
        InformationPaper =2,
    }
}
