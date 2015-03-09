namespace Nato.Cms.Models.Domain
{
    public class MultiLinkDocument:ChangeProposal
    {
        public int MlNumber { get; private set; }

        protected MultiLinkDocument() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mlNumber"></param>
        /// <param name="configurationItemId"></param>
        /// <param name="changePropNumber"></param>
        /// <param name="docTypeId"></param>
        /// <param name="nationId"></param>
        /// <param name="id"></param>
        public MultiLinkDocument(int mlNumber,int configurationItemId,int changePropNumber,int docTypeId,int nationId, int id = default(int)) : base(configurationItemId,changePropNumber,docTypeId,nationId,id)
        {
            MlNumber = mlNumber;
        }
    }
}
