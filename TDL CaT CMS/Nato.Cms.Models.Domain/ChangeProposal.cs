using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class ChangeProposal : Document
    {
        [ForeignKey("ConfigItem")]
        public int ConfigItemId { get; private set; }

        public int ChangeProposalNumber { get; private set; }


        protected ChangeProposal() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configItemId"></param>
        /// <param name="changeProposalNumber"></param>
        /// <param name="docTypeId"></param>
        /// <param name="nationId"></param>
        /// <param name="id"></param>
        public ChangeProposal(int configItemId,int changeProposalNumber,int docTypeId,int nationId,int id = default(int)):base (docTypeId,nationId,id)
        {
            ConfigItemId = configItemId;
            ChangeProposalNumber = changeProposalNumber;
        }

        public virtual ConfigurationItem ConfigItem { get; set; }
    }
}
