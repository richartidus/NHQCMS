using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// The AC322 document sub types
    /// </summary>
    public enum Ac322DocumentSubType
    {
        [ShowOnNewAc322Document]
        Agenda = 1,

        [ShowOnNewAc322Document]
        [Display(Name="Decision Sheet")]
        DecisionSheet=2,

        [ShowOnNewAc322Document]
        Document=3,

        [ShowOnNewAc322Document]
        Notice=4,

        [ShowOnNewAc322Document]
        Record=5,

        [ShowOnNewAc322Document]
        [Display(Name="Working Paper")]
        WorkingPaper=6,

        [ShowOnNewAc322ExtendedDocument]
        Addendum = 7,

        [ShowOnNewAc322ExtendedDocument]
        Corrigendum = 8,

        [ShowOnNewAc322ExtendedDocument]
        Modification = 9,

        [ShowOnNewAc322ExtendedDocument]
        [Display(Name="Action Sheet")]
        ActionSheet = 10,
        
        [ShowOnNewAc322ExtendedDocument]
        Revision = 11
    }

}
