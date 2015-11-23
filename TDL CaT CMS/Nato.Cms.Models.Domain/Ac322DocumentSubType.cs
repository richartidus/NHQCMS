using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// The AC322 document sub types
    /// </summary>
    public enum Ac322DocumentSubType
    {
        Agenda = 1,
        [Display(Name="Decision Sheet")]
        DecisionSheet=2,
        Document=3,
        Notice=4,
        Record=5,
        [Display(Name="Working Paper")]
        WorkingPaper=6,
        Addendum = 7,
        Corrigendum = 8,
        Modification = 9
    }
}
